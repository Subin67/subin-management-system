using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>
    /// Rounded input frame that wraps one child control (TextBox / ComboBox / DateTimePicker...).
    /// Drop the input onto it in the designer; it centres and sizes the child automatically and
    /// draws a gold border while the child has focus.
    /// </summary>
    public class FieldHost : Panel
    {
        private bool focused;

        public FieldHost()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Margin = new Padding(0, 7, 0, 7);
            Height = 40;
            Click += (s, e) => { if (Inner != null) Inner.Focus(); };
        }

        /// <summary>Use tighter padding (10/4/6) instead of the default (12/6/8).</summary>
        [Category("Appearance"), DefaultValue(false)]
        public bool Compact { get; set; }

        private Control Inner { get { return Controls.Count > 0 ? Controls[0] : null; } }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control.BackColor = Color.White;
            e.Control.GotFocus += (s, a) => { focused = true; Invalidate(); };
            e.Control.LostFocus += (s, a) => { focused = false; Invalidate(); };
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Control inner = Inner;
            if (inner == null) return;

            bool text = inner is TextBox;
            int pad = text ? (Compact ? 10 : 12) : (Compact ? 4 : 6);
            int vInset = Compact ? 6 : 8;
            int w = Math.Max(20, Width - 2 * pad);

            if (text)
            {
                inner.Width = w;
                inner.Location = new Point(pad, (Height - inner.Height) / 2);
            }
            else
            {
                int h = Math.Min(inner.Height, Height - vInset);
                inner.SetBounds(pad, (Height - h) / 2, w, h);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var br = new SolidBrush(Color.White))
                e.Graphics.FillRectangle(br, ClientRectangle);
            using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            using (var pen = new Pen(focused ? Theme.Gold : Theme.Line, focused ? 1.75f : 1f))
                e.Graphics.DrawPath(pen, path);
            base.OnPaint(e);
        }
    }
}
