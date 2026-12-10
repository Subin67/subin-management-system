using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>KPI tile with a title, a large value and a short description line, plus a gold accent bar.</summary>
    public class StatCardDetailed : Control
    {
        private static readonly Font TitleFont = new Font("Segoe UI", 9.5f);
        private static readonly Font ValueFont = new Font("Segoe UI Semibold", 22f);
        private static readonly Font ValueFontSmall = new Font("Segoe UI Semibold", 15f);
        private static readonly Font DescFont = new Font("Segoe UI", 8.5f);

        private string title = "";
        private string desc = "";
        private bool featured;
        private string text = "-";

        public StatCardDetailed()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(260, 104);
            BackColor = Theme.Bg;
        }

        [Category("Appearance"), DefaultValue("")]
        public string Title { get { return title; } set { title = value ?? ""; Invalidate(); } }

        [Category("Appearance"), DefaultValue("")]
        public string Description { get { return desc; } set { desc = value ?? ""; Invalidate(); } }

        [Category("Appearance"), DefaultValue(false), Description("Dark navy style used for the headline figure.")]
        public bool Featured { get { return featured; } set { featured = value; Invalidate(); } }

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

            using (var br = new SolidBrush(Theme.Gold))
                g.FillRectangle(br, 18, 22, 3, 60);

            int textWidth = Width - 52;
            Color soft = featured ? Color.FromArgb(148, 163, 184) : Theme.Muted;
            Color strong = featured ? Color.White : Theme.Navy;
            var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

            // Long values (e.g. big revenue totals) drop to a smaller size instead of being cut off
            Font valueFont = TextRenderer.MeasureText(text, ValueFont).Width <= textWidth ? ValueFont : ValueFontSmall;

            TextRenderer.DrawText(g, title, TitleFont, new Rectangle(34, 14, textWidth, 20), soft, flags);
            TextRenderer.DrawText(g, text, valueFont, new Rectangle(34, 36, textWidth, 36), strong, flags);
            TextRenderer.DrawText(g, desc, DescFont, new Rectangle(34, 76, textWidth, 18), soft, flags);
        }
    }
}
