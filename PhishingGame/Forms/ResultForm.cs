using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PhishingGame.Helpers;
using PhishingGame.Models;

namespace PhishingGame.Forms
{
    // Tekrar Oyna butonu DialogResult.Retry, Ana Menü butonu DialogResult.OK döndürür
    // (butonların DialogResult özelliği tasarımcıda ayarlı)
    public partial class ResultForm : Form
    {
        public ResultForm(GameResult result, List<Question> wrongQuestions)
        {
            InitializeComponent();

            lblTitle.Text = result.Passed
                ? "Tebrikler, Seviye " + result.Level + " tamamlandı!"
                : "Canların bitti!";
            pnlHeader.BackColor = result.Passed ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);
            pnlHeader.SecondColor = result.Passed ? Color.FromArgb(13, 148, 136) : Color.FromArgb(190, 24, 93);
            lblMessage.Text = GetMessage(result, wrongQuestions.Count);
            lblScore.Text = "Puan: " + result.Score;
            lblCounts.Text = "Doğru: " + result.Correct + "     Yanlış: " + result.Wrong;

            lblBadges.Text = result.NewBadges.Count == 0
                ? ""
                : "Yeni rozet: " + string.Join(", ", result.NewBadges);

            foreach (Question q in wrongQuestions)
                dgvWrong.Rows.Add(q.Content, q.IsPhishing ? "Tuzak" : "Güvenli", q.Explanation);

            lblWrongTitle.Text = wrongQuestions.Count == 0
                ? "Hiç yanlışın yok!"
                : "Yanlış cevapladığın mesajlar";
        }

        private string GetMessage(GameResult result, int wrongCount)
        {
            if (!result.Passed) return "Aşağıdaki açıklamaları oku ve tekrar dene.";
            if (result.Level < LevelRules.LastLevel)
                return "Seviye " + (result.Level + 1) + " oynanabilir. Oradaki tuzaklar daha zor!";
            if (wrongCount == 0) return "Kusursuz! Hiçbir tuzağa düşmedin.";
            return "Sen gerçek bir phishing avcısısın!";
        }

        private void ResultForm_Shown(object sender, System.EventArgs e)
        {
            dgvWrong.ClearSelection();
        }
    }
}
