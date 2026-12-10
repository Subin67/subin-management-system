using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>Bordered text input with a native placeholder, focus ring, and an optional
    /// Show/Hide toggle for password fields. Drop it in the designer and set Placeholder / IsPassword.</summary>
    public class LoginInput : Panel
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        public readonly TextBox Box;
        private readonly Label toggle;
        private bool focused;
        private string placeholder = "";

        public LoginInput()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Size = new Size(360, 42);

            Box = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Theme.Navy,
                BackColor = Color.White
            };
            Box.Enter += (s, e) => { focused = true; Invalidate(); };
            Box.Leave += (s, e) => { focused = false; Invalidate(); };
            Box.HandleCreated += (s, e) => SendMessage(Box.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
            Controls.Add(Box);

            toggle = new Label
            {
                Text = "Show",
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = Theme.Muted,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                BackColor = Color.White,
                Visible = false
            };
            toggle.Click += (s, e) =>
            {
                Box.UseSystemPasswordChar = !Box.UseSystemPasswordChar;
                toggle.Text = Box.UseSystemPasswordChar ? "Show" : "Hide";
                Box.Focus();
            };
            Controls.Add(toggle);

            Click += (s, e) => Box.Focus();
        }

        [Category("Appearance"), DefaultValue("")]
        public string Placeholder
        {
            get { return placeholder; }
            set { placeholder = value ?? ""; }
        }

        [Category("Behavior"), DefaultValue(false), Description("Masks input and shows a Show/Hide toggle.")]
        public bool IsPassword
        {
            get { return toggle != null && toggle.Visible; }
            set
            {
                if (toggle == null || Box == null) return;
                toggle.Visible = value;
                Box.UseSystemPasswordChar = value;
                toggle.Text = "Show";
                PerformLayout();
            }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (Box == null || toggle == null) return;
            int right = toggle.Visible ? 56 : 0;
            Box.Width = Math.Max(20, Width - 28 - right);
            Box.Location = new Point(14, (Height - Box.Height) / 2);
            if (toggle.Visible) toggle.SetBounds(Width - 56, 1, 50, Height - 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            using (var pen = new Pen(focused ? Theme.Gold : Theme.Line, focused ? 1.75f : 1f))
                e.Graphics.DrawPath(pen, path);
        }
    }
}
