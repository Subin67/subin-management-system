using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>Small KPI tile: title on top, big value below, coloured accent bar on the left.</summary>
    public class StatCard : Control
    {
        private static readonly Font TitleFont = new Font("Segoe UI", 9f);
        private static readonly Font ValueFont = new Font("Segoe UI Semibold", 20f);
        private static readonly Font ValueFontSmall = new Font("Segoe UI Semibold", 14f);

        private string title = "";
        private bool featured;
        private string text = "-";
        private Color accent = Theme.Gold;

        public StatCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(180, 96);
            BackColor = Theme.Bg;
        }

        [Category("Appearance"), DefaultValue("")]
        public string Title { get { return title; } set { title = value ?? ""; Invalidate(); } }

        [Category("Appearance"), DefaultValue(false), Description("Dark navy style used for the main figure.")]
        public bool Featured { get { return featured; } set { featured = value; Invalidate(); } }

        [Category("Appearance")]
        public Color Accent { get { return accent; } set { accent = value; Invalidate(); } }
        private bool ShouldSerializeAccent() { return accent != Theme.Gold; }
        private void ResetAccent() { Accent = Theme.Gold; }

        [Category("Appearance"), DefaultValue("-")]
        public string Value { get { return text; } set { text = value ?? ""; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 10))
            {
                using (var br = new SolidBrush(featured ? Theme.Navy : Color.White))
                    g.FillPath(br, path);
                if (!featured)
                    using (var pen = new Pen(Theme.Line))
                        g.DrawPath(pen, path);
            }

            using (var br = new SolidBrush(featured ? Theme.Gold : accent))
                g.FillRectangle(br, 16, 22, 3, 52);

            int textWidth = Width - 46;
            Color soft = featured ? Color.FromArgb(148, 163, 184) : Theme.Muted;
            Color strong = featured ? Color.White : Theme.Navy;
            var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

            Font valueFont = TextRenderer.MeasureText(text, ValueFont).Width <= textWidth ? ValueFont : ValueFontSmall;

            TextRenderer.DrawText(g, title, TitleFont, new Rectangle(30, 22, textWidth, 20), soft, flags);
            TextRenderer.DrawText(g, text, valueFont, new Rectangle(30, 46, textWidth, 32), strong, flags);
        }
    }
}
