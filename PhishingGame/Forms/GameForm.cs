using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PhishingGame.Data;
using PhishingGame.Helpers;
using PhishingGame.Models;

namespace PhishingGame.Forms
{
    public partial class GameForm : Form
    {
        private const int MaxLives = 3;

        private readonly Color green = Color.FromArgb(22, 163, 74);
        private readonly Color red = Color.FromArgb(220, 38, 38);
        private readonly Color amber = Color.FromArgb(217, 119, 6);

        private readonly User user;
        private readonly List<Question> questions;

        private int index;            // Ekrandaki sorunun sırası (0'dan başlar)
        private int lives = MaxLives;
        private int combo;            // Art arda doğru sayısı
        private int secondsPerQuestion;   // Ekrandaki sorunun toplam süresi
        private int remaining;        // Kalan saniye
        private bool answered;        // Ekrandaki soru cevaplandı mı?
        private bool paused;          // Oyun duraklatıldı mı?
        private bool hintUsed;        // Bu oyundaki tek ipucu hakkı kullanıldı mı?
        private bool hintOnQuestion;  // İpucu ekrandaki soruda mı kullanıldı?

        // Oyun bitince MainForm bu iki özelliği okur
        public GameResult Result { get; } = new GameResult();
        public List<Question> WrongQuestions { get; } = new List<Question>();

        public GameForm(User user, int level, List<Question> questions)
        {
            InitializeComponent();
            this.user = user;
            this.questions = questions;
            Result.Level = level;
            Text = "Phishing Avcısı - Seviye " + level;
        }

        private void GameForm_Shown(object sender, EventArgs e)
        {
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            Question q = questions[index];
            lblCategory.Text = q.Category;
            picCategory.Image = Images.Category(q.Category);
            lblSender.Text = "Gönderen / Kaynak: " + q.Sender;
            txtContent.Text = q.Content;

            answered = false;
            hintOnQuestion = false;
            secondsPerQuestion = LevelRules.Seconds(Result.Level, index);   // Seviye 3'te giderek azalır
            remaining = secondsPerQuestion;
            progressTime.Maximum = secondsPerQuestion;
            pnlFeedback.Visible = false;
            SetAnswerButtons(true);
            btnNext.Enabled = false;
            txtContent.Select(0, 0);
            txtContent.Focus();   // Enter'a basılınca yanlışlıkla cevap verilmesin

            UpdateStatus();
            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            remaining--;
            UpdateStatus();
            if (remaining <= 0) GiveAnswer(null);   // null = süre doldu
            else if (remaining <= 5) Sounds.Tick();
        }

        private void btnSafe_Click(object sender, EventArgs e)
        {
            GiveAnswer(false);
        }

        private void btnTrap_Click(object sender, EventArgs e)
        {
            GiveAnswer(true);
        }

        // saysPhishing: true = Tuzak, false = Güvenli, null = süre doldu
        private void GiveAnswer(bool? saysPhishing)
        {
            if (answered || paused) return;
            answered = true;
            timer.Stop();
            SetAnswerButtons(false);

            Question q = questions[index];
            bool isCorrect = saysPhishing == q.IsPhishing;
            Result.Answers.Add(new Answer { Category = q.Category, IsCorrect = isCorrect });

            if (isCorrect)
            {
                combo++;
                Result.MaxCombo = Math.Max(Result.MaxCombo, combo);
                int points = CalculatePoints();
                Result.Score += points;
                Result.Correct++;
                lblFeedback.Text = "Doğru! +" + points + " puan";
            }
            else
            {
                combo = 0;
                lives--;
                Result.Wrong++;
                WrongQuestions.Add(q);
                lblFeedback.Text = (saysPhishing == null ? "Süre doldu!" : "Yanlış!") +
                    " Doğru cevap: " + (q.IsPhishing ? "Tuzak" : "Güvenli");
            }

            if (isCorrect) Sounds.Correct();
            else Sounds.Wrong();

            lblFeedback.ForeColor = isCorrect ? green : red;
            picFeedback.Image = Images.Get(isCorrect ? "dogru.png" : "yanlis.png");
            lblExplanation.Text = q.Explanation;
            pnlFeedback.Visible = true;
            UpdateStatus();

            btnNext.Text = IsGameOver() ? "Sonucu Gör" : "İleri (Enter)";
            btnNext.Enabled = true;
            btnNext.Focus();
        }

        private int CalculatePoints()
        {
            int points = hintOnQuestion ? 5 : 10;
            if (remaining > secondsPerQuestion / 2.0)   // Hız bonusu
            {
                points += 3;
                Result.FastCount++;
            }
            if (combo >= 3) points += 5;   // Kombo bonusu
            return points;
        }

        private bool IsGameOver()
        {
            return lives == 0 || index == questions.Count - 1;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!answered) return;
            if (IsGameOver())
            {
                FinishGame();
                return;
            }
            index++;
            ShowQuestion();
        }

        private void FinishGame()
        {
            Result.Passed = lives > 0;
            Result.PlayedAt = DateTime.Now;
            try
            {
                ScoreRepository.Save(user.Id, Result);
                // Seviye geçildiyse bir sonraki açılır
                int next = Result.Level + 1;
                if (Result.Passed && next <= LevelRules.LastLevel && user.UnlockedLevel < next)
                {
                    UserRepository.UnlockLevel(user.Id, next);
                    user.UnlockedLevel = next;
                }
                // Yalnızca ilk kez kazanılan rozetler sonuç ekranında gösterilir
                foreach (string badge in BadgeRules.GetEarned(Result))
                    if (BadgeRepository.Add(user.Id, badge)) Result.NewBadges.Add(badge);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Skor kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            DialogResult = DialogResult.OK;   // Formu kapatır
        }

        private void UpdateStatus()
        {
            lblQuestionNo.Text = "Soru " + (index + 1) + " / " + questions.Count;
            lblScore.Text = "Puan: " + Result.Score;
            ShowLives();
            lblCombo.Text = "Kombo: " + combo;
            lblTime.Text = remaining + " sn";
            lblTime.ForeColor = remaining <= 5 ? red : Color.FromArgb(30, 41, 59);
            progressTime.Value = remaining;
        }

        // Kalan can kadar dolu kalp, giden canlar için soluk kalp gösterir
        private void ShowLives()
        {
            PictureBox[] hearts = { picLife1, picLife2, picLife3 };
            for (int i = 0; i < hearts.Length; i++)
                hearts[i].Image = Images.Get(i < lives ? "kalp.png" : "kalp_bos.png");
        }

        private void SetAnswerButtons(bool enabled)
        {
            btnSafe.Enabled = enabled;
            btnTrap.Enabled = enabled;
            btnHint.Enabled = enabled && !hintUsed;
            btnPause.Enabled = enabled;   // Cevaptan sonra süre zaten durur
        }

        private void btnHint_Click(object sender, EventArgs e)
        {
            UseHint();
        }

        private void UseHint()
        {
            if (hintUsed || answered || paused) return;
            hintUsed = true;
            hintOnQuestion = true;
            btnHint.Enabled = false;
            btnHint.Text = "İpucu bitti";

            lblFeedback.Text = "İpucu";
            lblFeedback.ForeColor = amber;
            picFeedback.Image = Images.Get("ipucu.png");
            lblExplanation.Text = HintRules.Get(questions[index].Category);
            pnlFeedback.Visible = true;
            txtContent.Focus();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            PauseGame();
        }

        private void btnResume_Click(object sender, EventArgs e)
        {
            ResumeGame();
        }

        // Süreyi durdurur. Mesaj gizlenir, yoksa oyuncu durdurup rahatça okuyabilirdi.
        private void PauseGame()
        {
            if (answered || paused) return;
            paused = true;
            timer.Stop();
            if (remaining > 1) remaining--;   // Sürekli duraklatıp süre kazanılmasın
            UpdateStatus();
            btnPause.Enabled = false;
            ShowPauseScreen(true);
            btnResume.Focus();
        }

        private void ResumeGame()
        {
            if (!paused) return;
            paused = false;
            ShowPauseScreen(false);
            btnPause.Enabled = true;
            txtContent.Focus();
            timer.Start();
        }

        // Duraklatma ekranı açıkken mesaj kartı ve cevap butonları görünmez
        private void ShowPauseScreen(bool show)
        {
            pnlPause.Visible = show;
            pnlCard.Visible = !show;
            btnSafe.Visible = !show;
            btnTrap.Visible = !show;
            btnHint.Enabled = !show && !hintUsed;
            pnlFeedback.Visible = !show && hintOnQuestion;
        }

        // Onay sorusu FormClosing içinde sorulur
        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Klavye kısayolları. Enter, formun AcceptButton özelliği sayesinde İleri'ye basar.
        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers != Keys.None) return;
            if (e.KeyCode == Keys.G) GiveAnswer(false);
            else if (e.KeyCode == Keys.T) GiveAnswer(true);
            else if (e.KeyCode == Keys.I) UseHint();
            else if (e.KeyCode == Keys.P && paused) ResumeGame();
            else if (e.KeyCode == Keys.P) PauseGame();
            else return;
            e.SuppressKeyPress = true;
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK || e.CloseReason != CloseReason.UserClosing) return;

            PauseGame();
            DialogResult answer = MessageBox.Show("Oyundan çıkarsan bu oyun kaydedilmez. Çıkılsın mı?",
                "Oyundan çık", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.No) e.Cancel = true;   // Oyun duraklatılmış olarak bekler
        }
    }
}
