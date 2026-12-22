using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PhishingGame.Data;
using PhishingGame.Helpers;
using PhishingGame.Models;

namespace PhishingGame.Forms
{
    public partial class StatsForm : Form
    {
        private readonly List<GameResult> history;   // En yeni oyun en başta

        public StatsForm(User user, bool showLeaderboard)
        {
            InitializeComponent();
            Text = "İstatistikler - " + user.Username;
            history = ScoreRepository.GetHistory(user.Id);

            // Hiç oyun yoksa boş grafik yerine bilgi yazısı görünür
            bool hasData = history.Count > 0;
            lblNoData.Visible = !hasData;
            chartPie.Visible = hasData;
            chartLine.Visible = hasData;
            chartColumn.Visible = hasData;
            btnExport.Enabled = hasData;
            if (hasData) FillCharts(user.Id);

            ShowWeakness(user.Id);
            cmbLevel.SelectedIndex = 0;   // Liderlik tablosunu da doldurur
            if (showLeaderboard) tabControl.SelectedTab = tabLeaderboard;
        }

        private void FillCharts(int userId)
        {
            // Pasta: toplam doğru / yanlış
            PlayerSummary summary = ScoreRepository.GetSummary(userId);
            var pie = chartPie.Series["Cevaplar"].Points;
            if (summary.TotalCorrect > 0)
                pie[pie.AddXY("Doğru", summary.TotalCorrect)].Color = Color.FromArgb(22, 163, 74);
            if (summary.TotalWrong > 0)
                pie[pie.AddXY("Yanlış", summary.TotalWrong)].Color = Color.FromArgb(220, 38, 38);

            // Çizgi: son 10 skor, eskiden yeniye
            int count = Math.Min(10, history.Count);
            for (int i = 0; i < count; i++)
                chartLine.Series["Puan"].Points.AddXY(i + 1, history[count - 1 - i].Score);

            // Sütun: kategoriye göre hata sayısı
            foreach (var item in ScoreRepository.GetErrorsByCategory(userId))
                chartColumn.Series["Hata"].Points.AddXY(item.Key, item.Value);
        }

        // Oyuncuya en çok yanıldığı kategoriyi ve ne yapması gerektiğini söyler
        private void ShowWeakness(int userId)
        {
            if (history.Count == 0) return;
            CategoryStat weak = ScoreRepository.GetWeakestCategory(userId);
            if (weak == null)
            {
                lblWeakTitle.Text = "Zayıf yönün yok, henüz hiç yanlış yapmadın!";
                return;
            }
            int percent = (int)Math.Round(100.0 * weak.Wrong / weak.Total);
            lblWeakTitle.Text = "Zayıf yönün: " + weak.Category + " (" + weak.Total + " soruda " +
                weak.Wrong + " yanlış, %" + percent + ")";
            lblWeakHint.Text = HintRules.Get(weak.Category);
        }

        private void cmbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable table = ScoreRepository.GetLeaderboard(cmbLevel.SelectedIndex + 1);
                var bars = chartLeaders.Series["Puan"].Points;
                dgvLeaderboard.Rows.Clear();
                bars.Clear();
                int rank = 1;
                foreach (DataRow row in table.Rows)
                {
                    dgvLeaderboard.Rows.Add(rank++, row["Oyuncu"], row["EnIyi"], row["Oyun"]);
                    bars.AddXY(row["Oyuncu"], row["EnIyi"]);   // Aynı skorlar çubuk grafikte
                }
                chartLeaders.Visible = table.Rows.Count > 0;
                dgvLeaderboard.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liderlik tablosu okunamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                ReportExporter.Export(saveFileDialog.FileName, history);
                MessageBox.Show("Rapor kaydedildi:\n" + saveFileDialog.FileName, "Rapor",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor kaydedilemedi. Dosya Excel'de açıksa kapatıp tekrar deneyin.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
