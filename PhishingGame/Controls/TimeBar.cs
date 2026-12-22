using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhishingGame.Controls
{
    // Süre azaldıkça yeşilden turuncuya, sonra kırmızıya dönen ProgressBar
    public class TimeBar : ProgressBar
    {
        public TimeBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            double ratio = Maximum == 0 ? 0 : (double)Value / Maximum;
            Color color = Color.FromArgb(22, 163, 74);
            if (ratio <= 0.5) color = Color.FromArgb(245, 158, 11);
            if (ratio <= 0.25) color = Color.FromArgb(220, 38, 38);

            e.Graphics.Clear(Parent == null ? BackColor : Parent.BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            DrawBar(e.Graphics, Color.FromArgb(226, 232, 240), Width);
            if (Value > 0) DrawBar(e.Graphics, color, (int)(Width * ratio));
        }

        private void DrawBar(Graphics g, Color color, int width)
        {
            if (width < Height) width = Height;   // Yuvarlak uçlar bozulmasın
            using (GraphicsPath path = ModernPanel.RoundedPath(new Rectangle(0, 0, width, Height), Height / 2 - 1))
            using (var brush = new SolidBrush(color))
                g.FillPath(brush, path);
        }
    }
}
