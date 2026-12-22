using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace PhishingGame.Helpers
{
    // Content\Sounds içindeki kısa sesleri çalar
    public static class Sounds
    {
        public static void Correct() { Play("dogru.wav"); }
        public static void Wrong() { Play("yanlis.wav"); }
        public static void Tick() { Play("sure.wav"); }

        private static void Play(string fileName)
        {
            if (!AppSettings.SoundOn) return;
            try
            {
                string path = Path.Combine(Application.StartupPath, "Content", "Sounds", fileName);
                using (var player = new SoundPlayer(path))
                {
                    player.Load();
                    player.Play();   // Arka planda çalar, oyunu bekletmez
                }
            }
            catch (Exception)
            {
                // Ses dosyası yoksa oyun sessiz devam eder
            }
        }
    }
}
