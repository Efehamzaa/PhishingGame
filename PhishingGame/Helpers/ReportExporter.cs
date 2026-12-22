using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PhishingGame.Models;

namespace PhishingGame.Helpers
{
    public static class ReportExporter
    {
        // Skor geçmişini Excel'in açabildiği CSV dosyasına yazar
        public static void Export(string path, List<GameResult> history)
        {
            var lines = new List<string> { "Tarih;Seviye;Puan;Doğru;Yanlış" };
            foreach (GameResult r in history)
            {
                string date = r.PlayedAt.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
                lines.Add(date + ";" + r.Level + ";" + r.Score + ";" + r.Correct + ";" + r.Wrong);
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
    }
}
