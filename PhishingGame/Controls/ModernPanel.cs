using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhishingGame.Controls
{
    // Yuvarlak köşeli kart veya iki renk geçişli başlık olarak kullanılan panel
    public class ModernPanel : Panel
    {
        [DefaultValue(0)]
        public int Radius { get; set; }          // 0 = köşeli

        [DefaultValue(typeof(Color), "")]
        public Color SecondColor { get; set; }   // Boş bırakılırsa renk geçişi olmaz

        public ModernPanel()
        {
            DoubleBuffered = true;   // Çizimde titremeyi önler
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width == 0 || Height == 0) return;
            Color end = SecondColor.IsEmpty ? BackColor : SecondColor;

            using (var brush = new LinearGradientBrush(ClientRectangle, BackColor, end, 0f))
            {
                if (Radius == 0)
                {
                    e.Graphics.FillRectangle(brush, ClientRectangle);
                    return;
                }
                e.Graphics.Clear(Parent == null ? BackColor : Parent.BackColor);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RoundedPath(ClientRectangle, Radius))
                    e.Graphics.FillPath(brush, path);
            }
        }

        // Dört köşesi yuvarlatılmış dikdörtgen yolu
        public static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            int right = r.Right - d - 1;
            int bottom = r.Bottom - d - 1;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(right, r.Top, d, d, 270, 90);
            path.AddArc(right, bottom, d, d, 0, 90);
            path.AddArc(r.Left, bottom, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
