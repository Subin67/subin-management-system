using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>Flat rounded button with an optional Segoe MDL2 glyph. Fully designer-editable.</summary>
    public class IconButton : Button
    {
        private static readonly bool HasMdl2 = FontInstalled("Segoe MDL2 Assets");
        private static readonly Font IconFont =
            new Font(HasMdl2 ? "Segoe MDL2 Assets" : "Segoe UI Symbol", 11f);
        private static readonly Font LabelFont = new Font("Segoe UI Semibold", 9.5f);
        private const int IconGap = 9;

        private bool hover, down;
        private string mdlGlyph = "";
        private string fallbackGlyph = "";

        public IconButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = LabelFont;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            BackColor = Theme.Bg;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Primary { get; set; }

        [Category("Appearance"), DefaultValue(false)]
        public bool Danger { get; set; }

        [Category("Appearance"), DefaultValue(""), Description("Segoe MDL2 Assets glyph (see Glyphs class).")]
        public string MdlGlyph
        {
            get { return mdlGlyph; }
            set { mdlGlyph = value ?? ""; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(""), Description("Glyph used when Segoe MDL2 Assets is not installed.")]
        public string FallbackGlyph
        {
            get { return fallbackGlyph; }
            set { fallbackGlyph = value ?? ""; Invalidate(); }
        }

        private string Glyph { get { return HasMdl2 ? mdlGlyph : fallbackGlyph; } }

        private static bool FontInstalled(string name)
        {
            foreach (var f in FontFamily.Families)
                if (string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var br = new SolidBrush(Parent != null ? Parent.BackColor : Theme.Bg))
                g.FillRectangle(br, ClientRectangle);

            Color fill, fore;
            if (Primary)
            {
                fill = down ? Color.FromArgb(51, 65, 85) : hover ? Theme.NavyHover : Theme.Navy;
                fore = Color.White;
            }
            else if (Danger)
            {
                fill = hover ? Color.FromArgb(254, 242, 242) : Color.White;
                fore = Theme.Danger;
            }
            else
            {
                fill = hover ? Theme.HoverFill : Color.White;
                fore = Theme.Navy;
            }
            if (!Enabled) { fill = Color.White; fore = Theme.Muted; }

            using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            {
                using (var br = new SolidBrush(fill))
                    g.FillPath(br, path);
                if (!Primary)
                    using (var pen = new Pen(Danger ? Color.FromArgb(254, 202, 202) : Theme.Line))
                        g.DrawPath(pen, path);
            }

            string glyph = Glyph;
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            Size textSize = TextRenderer.MeasureText(g, Text, LabelFont, Size.Empty, flags);
            Size iconSize = string.IsNullOrEmpty(glyph)
                ? Size.Empty
                : TextRenderer.MeasureText(g, glyph, IconFont, Size.Empty, flags);

            int total = textSize.Width + (iconSize.Width > 0 ? iconSize.Width + IconGap : 0);
            int x = Math.Max(8, (Width - total) / 2);

            if (iconSize.Width > 0)
            {
                TextRenderer.DrawText(g, glyph, IconFont,
                    new Rectangle(x, 0, iconSize.Width, Height), fore, flags);
                x += iconSize.Width + IconGap;
            }
            TextRenderer.DrawText(g, Text, LabelFont,
                new Rectangle(x, 0, textSize.Width, Height), fore, flags);
        }
    }
}
