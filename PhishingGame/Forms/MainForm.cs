using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PhishingGame.Data;
using PhishingGame.Helpers;
using PhishingGame.Models;

namespace PhishingGame.Forms
{
    public partial class MainForm : Form
    {
        private readonly User user;

        // Giriş yapan kullanıcı LoginForm'dan constructor ile gelir
        public MainForm(User user)
        {
            InitializeComponent();
            this.user = user;
            mnuSound.Checked = AppSettings.SoundOn;
            lblWelcome.Text = "Hoş geldin, " + user.Username + "!";
            UpdateLevelLock();
        }

        // Açılmamış seviyelerin butonu ve menüsü pasiftir
        private void UpdateLevelLock()
        {
            ShowLevel(1, btnLevel1, mnuLevel1, lblLevel1Info, "20 saniye", "Bariz tuzaklar");
            ShowLevel(2, btnLevel2, mnuLevel2, lblLevel2Info, "15 saniye", "İnce tuzaklar");
            ShowLevel(3, btnLevel3, mnuLevel3, lblLevel3Info, "20 saniyeden 8'e azalan süre", "Çok zor tuzaklar");
        }

        private void ShowLevel(int level, Button button, ToolStripMenuItem menuItem, Label info,
            string time, string description)
        {
            bool unlocked = user.UnlockedLevel >= level;
            button.Enabled = unlocked;
            menuItem.Enabled = unlocked;
            button.Text = unlocked ? "Oyna" : "Kilitli";
            info.Text = LevelRules.QuestionCount(level) + " soru\n" + time + "\n" + description;
            if (!unlocked) info.Text += "\nÖnce Seviye " + (level - 1) + " geçilmeli";
        }
        private void PlayLevel(int level)
        {
            DialogResult answer;
            do
            {
                List<Question> questions = LoadQuestions(level);
                if (questions == null) return;

                using (var game = new GameForm(user, level, questions))
                {
                    if (game.ShowDialog(this) != DialogResult.OK) return;   // Oyun yarıda kapatıldı

                    UpdateLevelLock();
                    using (var result = new ResultForm(game.Result, game.WrongQuestions))
                        answer = result.ShowDialog(this);
                }
            } while (answer == DialogResult.Retry);   // Tekrar Oyna
        }

        // Soru dosyası yoksa veya bozuksa mesaj gösterir ve null döndürür
        private List<Question> LoadQuestions(int level)
        {
            try
            {
                List<Question> questions = QuestionLoader.Load(level, LevelRules.QuestionCount(level));
                if (questions.Count > 0) return questions;
                ShowError("Bu seviye için soru bulunamadı.");
            }
            catch (Exception ex)
            {
                ShowError("Soru dosyası (Content\\sorular.json) okunamadı:\n" + ex.Message);
            }
            return null;
        }

        private void Level1_Click(object sender, EventArgs e)
        {
            PlayLevel(1);
        }

        private void Level2_Click(object sender, EventArgs e)
        {
            PlayLevel(2);
        }

        private void Level3_Click(object sender, EventArgs e)
        {
            PlayLevel(3);
        }

        private void mnuStats_Click(object sender, EventArgs e)
        {
            OpenStats(false);
        }

        private void mnuLeaderboard_Click(object sender, EventArgs e)
        {
            OpenStats(true);
        }

        private void OpenStats(bool showLeaderboard)
        {
            try
            {
                using (var stats = new StatsForm(user, showLeaderboard))
                    stats.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ShowError("İstatistikler okunamadı:\n" + ex.Message);
            }
        }

        private void mnuProfile_Click(object sender, EventArgs e)
        {
            try
            {
                using (var profile = new ProfileForm(user))
                    profile.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ShowError("Profil okunamadı:\n" + ex.Message);
            }
        }

        private void mnuHowToPlay_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Gelen kartı oku ve süre bitmeden karar ver: Güvenli mi, Tuzak mı?\n\n" +
                "• Doğru cevap: +10 puan\n" +
                "• Sürenin yarısı dolmadan doğru cevap: +3 puan\n" +
                "• Art arda 3. doğrudan itibaren her doğruya: +5 kombo puanı\n" +
                "• Yanlış cevap veya süre dolması: 1 can gider, kombo sıfırlanır\n\n" +
                "3 canın var. Canların bitmeden tüm soruları tamamlarsan seviyeyi geçersin.\n\n" +
                "İpucu: Oyun başına 1 kez kullanılır, o sorunun temel puanı 10 yerine 5 olur.\n" +
                "Seviye 3'te süre her soruda 1 saniye azalır (20'den 8'e).\n" +
                "Duraklatınca süre durur ve mesaj gizlenir; her duraklatma 1 saniye götürür.\n\n" +
                "Kısayollar: G = Güvenli, T = Tuzak, Enter = İleri, P = Duraklat, I = İpucu",
                "Nasıl Oynanır", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Phishing Avcısı\n\nOltalama (phishing) mesajlarını tanımayı öğreten oyun.\n" +
                "Görsel Programlama proje ödevi.\n\nOyundaki tüm kişi, kurum ve adresler hayalidir.",
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuSound_Click(object sender, EventArgs e)
        {
            AppSettings.SoundOn = !AppSettings.SoundOn;
            mnuSound.Checked = AppSettings.SoundOn;
            AppSettings.Save();
        }

        // Retry sonucu LoginForm'a "oturum kapatıldı" anlamına gelir
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Retry;
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
