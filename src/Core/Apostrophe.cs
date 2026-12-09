using System.Text;

namespace YangiAlifbo.Core
{
    /// <summary>
    /// v3.4.0: apostrof tuzatish. Harflar o'zgarmaydi, faqat belgi bir xil bo'ladi:
    /// o va g dan keyingi apostrof (o', g') -> ʻ (U+02BB), boshqa joyda (ma'no, Is'hoq) -> ʼ (U+02BC).
    /// Chet so'zlar (c, w bor) va ö/ğ/ş/ç li yangi lotin so'zlari ham xuddi shu qoida bilan ishlanadi,
    /// lekin chet so'zga tegilmaydi (Microsoft's).
    /// </summary>
    internal static class ApostropheRules
    {
        public static string Word(string w)
        {
            if (LatinUtil.IsForeign(w)) return w;
            StringBuilder sb = null;
            for (int i = 0; i < w.Length; i++)
            {
                char c = w[i];
                if (!Tokenizer.IsApostrophe(c)) { if (sb != null) sb.Append(c); continue; }
                char prev = i > 0 ? char.ToLowerInvariant(w[i - 1]) : '\0';
                char want = (prev == 'o' || prev == 'g') ? Converter.Okina : Converter.Tutuq;
                if (want != c && sb == null) sb = new StringBuilder(w, 0, i, w.Length);
                if (sb != null) sb.Append(want);
            }
            return sb == null ? w : sb.ToString();
        }
    }
}
