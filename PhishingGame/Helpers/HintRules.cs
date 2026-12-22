namespace PhishingGame.Helpers
{
    // Kategoriye göre ipucu. Oyunda ve istatistiklerdeki öneride kullanılır.
    public static class HintRules
    {
        public static string Get(string category)
        {
            if (category == "Link")
                return "Adresi ilk / işaretine kadar al ve sağdan sola oku. En sondaki alan adı gerçekten o kuruma mı ait?";
            if (category == "E-posta")
                return "Gönderenin @ işaretinden sonrasını harf harf oku. Ek varsa uzantısına, istenen işlemin olağan olup olmadığına bak.";
            return "Gönderen adı taklit edilebilir, ona güvenme. Mesaj senden para, kod veya link üzerinden işlem istiyor mu?";
        }
    }
}
