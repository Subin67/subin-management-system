using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>Responsive grid that lays out child cards (StatCard etc.) in equal columns.</summary>
    public class CardGrid : Panel
    {
        private const int Gap = 14;
        private int cardHeight = 96;

        public CardGrid()
        {
            Dock = DockStyle.Top;
            BackColor = Theme.Bg;
            Height = cardHeight;
        }

        [Category("Layout"), DefaultValue(96)]
        public int CardHeight
        {
            get { return cardHeight; }
            set { cardHeight = value; PerformLayout(); }
        }

        [Category("Layout"), DefaultValue(170)]
        public int MinCardWidth { get; set; } = 170;

        [Category("Layout"), DefaultValue(4)]
        public int MaxColumns { get; set; } = 4;

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int n = Controls.Count;
            if (n == 0 || Width <= 0) return;

            int cols = Math.Max(1, Math.Min(MaxColumns, (Width + Gap) / (MinCardWidth + Gap)));
            int w = Math.Max(90, (Width - (cols - 1) * Gap) / cols);

            for (int i = 0; i < n; i++)
                Controls[i].SetBounds((i % cols) * (w + Gap), (i / cols) * (cardHeight + Gap), w, cardHeight);

            int rows = (n + cols - 1) / cols;
            int h = rows * cardHeight + (rows - 1) * Gap;
            if (Height != h) Height = h;
        }
    }
}
