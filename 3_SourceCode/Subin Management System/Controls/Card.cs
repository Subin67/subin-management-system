using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>
    /// White rounded card with an optional heading. Drop child controls straight onto it in the designer;
    /// Padding automatically reserves room for the heading.
    /// </summary>
    public class Card : Panel
    {
        private const int HeadingHeight = 30;
        private static readonly Font HeadingFont = new Font("Segoe UI Semibold", 11f);
        private string heading = "";

        public Card()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg;
            Padding = new Padding(20, 18, 20, 18);
        }

        [Category("Appearance"), DefaultValue(""), Description("Heading text painted at the top of the card.")]
        public string Heading
        {
            get { return heading; }
            set { heading = value ?? ""; Invalidate(); PerformLayout(); }
        }

        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle r = base.DisplayRectangle;
                if (heading.Length > 0)
                {
                    r.Y += HeadingHeight;
                    r.Height = System.Math.Max(0, r.Height - HeadingHeight);
                }
                return r;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brBg = new SolidBrush(Theme.Bg))
                e.Graphics.FillRectangle(brBg, ClientRectangle);
            using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 12))
            {
                using (var br = new SolidBrush(Color.White))
                    e.Graphics.FillPath(br, path);
                using (var pen = new Pen(Theme.Line))
                    e.Graphics.DrawPath(pen, path);
            }
            if (heading.Length > 0)
                TextRenderer.DrawText(e.Graphics, heading, HeadingFont,
                    new Rectangle(Padding.Left, Padding.Top, Width - Padding.Horizontal, HeadingHeight),
                    Theme.Navy, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding);
            base.OnPaint(e);
        }
    }
}
