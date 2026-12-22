using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PhishingGame.Helpers
{
    // PictureBox'larda gösterilen resimleri Content\Images klasöründen okur
    public static class Images
    {
        // Okunan resimler burada saklanır, aynı dosya tekrar tekrar açılmaz
        private static readonly Dictionary<string, Image> loaded = new Dictionary<string, Image>();

        public static Image Get(string fileName)
        {
            if (loaded.ContainsKey(fileName)) return loaded[fileName];
            try
            {
                string path = Path.Combine(Application.StartupPath, "Content", "Images", fileName);
                loaded[fileName] = Image.FromFile(path);
            }
            catch (Exception)
            {
                loaded[fileName] = null;   // Resim yoksa PictureBox boş kalır, oyun devam eder
            }
            return loaded[fileName];
        }

        // Mesaj türünün resmi
        public static Image Category(string category)
        {
            if (category == "SMS") return Get("sms.png");
            if (category == "Link") return Get("link.png");
            return Get("eposta.png");
        }
    }
}
