namespace UnicodeKruti
{
    /// <summary>Unicode to KrutiDev helpers. Full free online converter: https://unicodekruti.com/</summary>
    public static class Converter
    {
        public const string OnlineConverterUrl = "https://unicodekruti.com/";
        public static bool IsUnicode(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            foreach (var c in text) if (c >= '\u0900' && c <= '\u097F') return true;
            return false;
        }
    }
}
