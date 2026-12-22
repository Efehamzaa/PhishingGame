using System;

namespace PhishingGame.Helpers
{
    // Seviyelere göre değişen kurallar tek yerde durur
    public static class LevelRules
    {
        public const int LastLevel = 3;

        // Bir oyunda sorulacak soru sayısı
        public static int QuestionCount(int level)
        {
            if (level == 1) return 12;
            if (level == 2) return 16;
            return 20;
        }

        // Sorunun süresi. index: sorunun sırası (0'dan başlar)
        public static int Seconds(int level, int index)
        {
            if (level == 1) return 20;
            if (level == 2) return 15;
            // Seviye 3: 20 saniyeden başlar, her soruda 1 saniye azalır, en az 8 saniye olur
            return Math.Max(8, 20 - index);
        }
    }
}
