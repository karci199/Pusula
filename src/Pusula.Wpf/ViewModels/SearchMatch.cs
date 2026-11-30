namespace Pusula.Wpf.ViewModels
{
    /// <summary>
    /// Arama karşılaştırması: büyük/küçük harf ve Türkçe harf farkı gözetilmez ("satimo" = "SATIMO", "isik" = "IŞIK").
    /// </summary>
    public static class SearchMatch
    {
        /// <summary><paramref name="text"/> içinde <paramref name="part"/> geçiyor mu.</summary>
        public static bool Contains(string text, string part)
        {
            return NoteSuggestion.Fold(text).Contains(NoteSuggestion.Fold(part));
        }
    }
}
