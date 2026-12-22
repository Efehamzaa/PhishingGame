using System.Collections.Generic;
using PhishingGame.Models;

namespace PhishingGame.Helpers
{
    // Rozetlerin listesi ve kazanma koşulları
    public static class BadgeRules
    {
        // Rozet adı ve nasıl kazanıldığı
        public static readonly string[,] All =
        {
            { "İlk Av", "Bir oyunu tamamla" },
            { "Şimşek", "Bir oyunda 10 hızlı doğru cevap ver" },
            { "Kombo Ustası", "Art arda 10 doğru yap" },
            { "Kusursuz", "Bir seviyeyi hiç yanlış yapmadan geç" },
            { "Dikkatli Avcı", "Seviye 2'yi geç" },
            { "Uzman Avcı", "Seviye 3'ü geç" }
        };

        // Biten oyunun hak ettiği rozetler
        public static List<string> GetEarned(GameResult result)
        {
            var earned = new List<string> { "İlk Av" };
            if (result.FastCount >= 10) earned.Add("Şimşek");
            if (result.MaxCombo >= 10) earned.Add("Kombo Ustası");
            if (result.Passed && result.Wrong == 0) earned.Add("Kusursuz");
            if (result.Passed && result.Level == 2) earned.Add("Dikkatli Avcı");
            if (result.Passed && result.Level == 3) earned.Add("Uzman Avcı");
            return earned;
        }
    }
}
