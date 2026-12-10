using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>Square gold rounded badge with a navy letter, used as the app's brand mark.
    /// Sizes itself to whatever Size is set in the designer (kept square).</summary>
    public class BrandMark : Panel
    {
        private string letter = "S";

        public BrandMark()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Theme.Navy;
            Size = new Size(52, 52);
        }

        [Category("Appearance"), DefaultValue("S")]
        public string Letter
        {
            get { return letter; }
            set { letter = value ?? ""; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            int size = System.Math.Min(Width, Height);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var path = Theme.RoundedRect(new Rectangle(0, 0, size - 1, size - 1), System.Math.Max(1, size / 4)))
            using (var br = new SolidBrush(Theme.Gold))
                g.FillPath(br, path);

            using (var f = new Font("Segoe UI", size * 0.38f, FontStyle.Bold))
                TextRenderer.DrawText(g, letter, f, new Rectangle(0, 0, size, size), Theme.Navy,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
