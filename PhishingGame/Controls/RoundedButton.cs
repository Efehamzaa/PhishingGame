using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhishingGame.Controls
{
    // Köşeleri yuvarlak, üzerine gelince rengi koyulaşan buton
    public class RoundedButton : Button
    {
        private bool hover;

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            base.OnMouseEnter(e);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            base.OnMouseLeave(e);
            Invalidate();
        }

        // Butonu Windows yerine biz çiziyoruz
        protected override void OnPaint(PaintEventArgs e)
        {
            Color back = BackColor;
            Color text = ForeColor;
            if (!Enabled)
            {
                back = Color.FromArgb(226, 232, 240);   // Pasif buton gri görünür
                text = Color.FromArgb(148, 163, 184);
            }
            else if (hover)
            {
                back = ControlPaint.Dark(BackColor, 0.05f);
            }

            e.Graphics.Clear(Parent == null ? BackColor : Parent.BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = ModernPanel.RoundedPath(ClientRectangle, 12))
            using (var brush = new SolidBrush(back))
                e.Graphics.FillPath(brush, path);

            // Klavyeyle seçili buton ince beyaz çerçeveyle belli olur
            if (Focused && Enabled)
            {
                Rectangle inner = Rectangle.Inflate(ClientRectangle, -4, -4);
                using (GraphicsPath path = ModernPanel.RoundedPath(inner, 9))
                using (var pen = new Pen(Color.FromArgb(150, Color.White)))
                    e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
