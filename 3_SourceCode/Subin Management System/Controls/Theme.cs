using System.Drawing;
using System.Drawing.Drawing2D;

namespace OOAD
{
    /// <summary>Shared colour palette and drawing helpers used by every form and custom control.</summary>
    public static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(248, 250, 252);
        public static readonly Color Navy = Color.FromArgb(15, 23, 42);
        public static readonly Color NavyHover = Color.FromArgb(30, 41, 59);
        public static readonly Color Gold = Color.FromArgb(234, 179, 8);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Line = Color.FromArgb(226, 232, 240);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Green = Color.FromArgb(22, 163, 74);
        public static readonly Color HoverFill = Color.FromArgb(255, 251, 235);

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>Segoe MDL2 glyph codes for IconButton.MdlGlyph.</summary>
    public static class Glyphs
    {
        public const string Save = "\uE74E";
        public const string Edit = "\uE70F";
        public const string Delete = "\uE74D";
        public const string Clear = "\uE894";
        public const string Import = "\uE896";
        public const string Export = "\uE898";
        public const string Search = "\uE721";
        public const string Print = "\uE749";
        public const string Sync = "\uE895";
    }
}
