using System;
using System.IO;
using System.Windows.Forms;

namespace PhishingGame.Helpers
{
    // settings.txt: 1. satır hatırlanan kullanıcı adı, 2. satır ses ayarı. Şifre asla yazılmaz.
    public static class AppSettings
    {
        private static readonly string path = Path.Combine(Application.StartupPath, "settings.txt");

        public static string LastUser { get; set; } = "";
        public static bool SoundOn { get; set; } = true;

        public static void Load()
        {
            try
            {
                if (!File.Exists(path)) return;
                string[] lines = File.ReadAllLines(path);
                if (lines.Length > 0) LastUser = lines[0].Trim();
                if (lines.Length > 1) SoundOn = lines[1].Trim() != "ses=0";
            }
            catch (Exception)
            {
                // Ayar okunamazsa varsayılanlarla devam edilir
            }
        }

        public static void Save()
        {
            try
            {
                File.WriteAllLines(path, new[] { LastUser, SoundOn ? "ses=1" : "ses=0" });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayarlar kaydedilemedi:\n" + ex.Message, "Ayarlar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
