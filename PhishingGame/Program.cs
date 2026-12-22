using System;
using System.Windows.Forms;
using PhishingGame.Data;
using PhishingGame.Forms;
using PhishingGame.Helpers;

namespace PhishingGame
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Database.Initialize();   // Tablolar yoksa oluşturulur
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı açılamadı:\n" + ex.Message, "Phishing Avcısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppSettings.Load();
            Application.Run(new LoginForm());
        }
    }
}
