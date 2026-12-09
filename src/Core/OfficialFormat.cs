using System;
using System.Collections.Generic;

namespace YangiAlifbo.Core
{
    /// <summary>Hujjatning o'qilgan holati. Aralash (bir necha xil) qiymat — double.NaN yoki null.</summary>
    public class FormatState
    {
        public double PageWidthPt, PageHeightPt;
        public bool Portrait;
        public double LeftPt, TopPt, RightPt, BottomPt;
        public string FontName;      // null yoki "" — aralash
        public double FontSizePt;    // NaN — aralash
        public double IndentPt;      // birinchi qator, NaN — aralash
        public bool SingleSpacing;
        public int Pages;
        public bool HasPageNumber;   // 2-betdan, yuqorida o'rtada
    }

    public class FormatRow
    {
        public string Name, Current, Required;
        /// <summary>true — talabga mos (yoki shart emas).</summary>
        public bool Ok;
        /// <summary>Shart emas (1 betli hujjatda sahifa raqami).</summary>
        public bool NotNeeded;
    }

    /// <summary>
    /// Rasmiy hujjat formati (videodagi UzOffice ko'rsatmasiga ko'ra: O'RQ-682 ilovasi).
    /// Qiymatlar bitta joyda — o'zgartirish kerak bo'lsa shu yerda.
    /// </summary>
    public static class OfficialFormat
    {
        public const double LeftMm = 30, TopMm = 20, RightMm = 20, BottomMm = 20;
        public const string FontName = "Times New Roman";
        public const double FontSizePt = 14;
        public const double IndentCm = 1.27;
        public const double A4WidthMm = 210, A4HeightMm = 297;

        const double Tol = 1.0; // punkt (Word yaxlitlashi uchun)

        public static double MmToPt(double mm) { return mm * 72.0 / 25.4; }
        public static double PtToMm(double pt) { return pt * 25.4 / 72.0; }
        public static double CmToPt(double cm) { return cm * 72.0 / 2.54; }
        public static double PtToCm(double pt) { return pt * 2.54 / 72.0; }

        static bool Near(double a, double b) { return !double.IsNaN(a) && Math.Abs(a - b) <= Tol; }

        static string Mm(double pt) { return double.IsNaN(pt) ? "aralash" : Math.Round(PtToMm(pt)) + " mm"; }

        public static List<FormatRow> Check(FormatState s)
        {
            var rows = new List<FormatRow>();
            Add(rows, "Qog'oz o'lchami", PaperName(s),
                "A4 (210×297 mm)", Near(s.PageWidthPt, MmToPt(A4WidthMm)) && Near(s.PageHeightPt, MmToPt(A4HeightMm)) ||
                                   Near(s.PageWidthPt, MmToPt(A4HeightMm)) && Near(s.PageHeightPt, MmToPt(A4WidthMm)));
            Add(rows, "Sahifa yo'nalishi", s.Portrait ? "Kitob (tik)" : "Albom", "Kitob (tik)", s.Portrait);
            Add(rows, "Chap hoshiya", Mm(s.LeftPt), LeftMm + " mm", Near(s.LeftPt, MmToPt(LeftMm)));
            Add(rows, "O'ng hoshiya", Mm(s.RightPt), RightMm + " mm", Near(s.RightPt, MmToPt(RightMm)));
            Add(rows, "Yuqori hoshiya", Mm(s.TopPt), TopMm + " mm", Near(s.TopPt, MmToPt(TopMm)));
            Add(rows, "Pastki hoshiya", Mm(s.BottomPt), BottomMm + " mm", Near(s.BottomPt, MmToPt(BottomMm)));
            Add(rows, "Shrift", string.IsNullOrEmpty(s.FontName) ? "aralash" : s.FontName, FontName,
                string.Equals(s.FontName, FontName, StringComparison.OrdinalIgnoreCase));
            Add(rows, "Matn kegli", double.IsNaN(s.FontSizePt) ? "aralash" : Math.Round(s.FontSizePt, 1) + " pt", FontSizePt + " pt",
                Near(s.FontSizePt, FontSizePt) && Math.Abs(s.FontSizePt - FontSizePt) < 0.05);
            Add(rows, "Xatboshi (satr boshi)", double.IsNaN(s.IndentPt) ? "aralash" : Math.Round(PtToCm(s.IndentPt), 2) + " sm",
                IndentCm.ToString("0.00").Replace('.', ',') + " sm", Near(s.IndentPt, CmToPt(IndentCm)));
            Add(rows, "Qatorlar oralig'i", s.SingleSpacing ? "Yakka (1)" : "boshqa", "Yakka (1)", s.SingleSpacing);
            var pn = new FormatRow { Name = "Sahifa raqami", Required = "Yuqorida o'rtada, 2-betdan" };
            if (s.Pages <= 1) { pn.Current = "Shart emas (1 bet)"; pn.Ok = true; pn.NotNeeded = true; }
            else { pn.Current = s.HasPageNumber ? "Mos" : "Yo'q"; pn.Ok = s.HasPageNumber; }
            rows.Add(pn);
            return rows;
        }

        static string PaperName(FormatState s)
        {
            double w = PtToMm(s.PageWidthPt), h = PtToMm(s.PageHeightPt);
            if (w > h) { double t = w; w = h; h = t; }
            return Math.Round(w) + "×" + Math.Round(h) + " mm";
        }

        static void Add(List<FormatRow> rows, string name, string cur, string req, bool ok)
        {
            rows.Add(new FormatRow { Name = name, Current = ok ? "Mos" : cur, Required = req, Ok = ok });
        }

        /// <summary>Talabga mos kelmagan ko'rsatkichlar soni (shart emaslar hisobga olinmaydi).</summary>
        public static int Mismatches(List<FormatRow> rows)
        {
            int n = 0;
            foreach (var r in rows) if (!r.Ok) n++;
            return n;
        }
    }
}
