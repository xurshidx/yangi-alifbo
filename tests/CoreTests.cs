using System;
using System.Collections.Generic;
using System.Text;
using YangiAlifbo.Core;

namespace YangiAlifbo.Tests
{
    public static class CoreTests
    {
        static int fails = 0;
        static int passes = 0;

        static void Eq(string expected, string actual, string name)
        {
            if (expected == actual) { passes++; return; }
            fails++;
            Console.WriteLine("FAIL " + name + ": kutilgan [" + expected + "], olindi [" + actual + "]");
        }

        static string Join(List<TextEdit> edits)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < edits.Count; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(edits[i].Start).Append('|').Append(edits[i].Length).Append('|').Append(edits[i].NewText);
            }
            return sb.ToString();
        }

        static void Conv(Direction d, string input, string expected)
        {
            Eq(expected, Converter.ConvertText(input, d), d + ": " + input);
        }

        /// <summary>Klaviatura simulyatsiyasi: \n = Enter, \t = Tab, \b = Backspace. Oxirgi o'zgarish: "bo'lak|1|yangi|o'chirish" yoki "bo'lak|0".</summary>
        static string Type(string keys)
        {
            var en = new AutoEngine();
            string res = "|0";
            foreach (char c in keys)
            {
                string before = en.Chunk;
                AutoAction a;
                if (c == ' ') a = en.End(Ender.Space);
                else if (c == '\n') a = en.End(Ender.Enter);
                else if (c == '\t') a = en.End(Ender.Tab);
                else if (c == '\b') { en.Backspace(); continue; }
                else { en.Char(c); continue; }
                res = a.Kind == AutoKind.Replace ? before + "|1|" + a.Text + "|" + a.Backspaces : before + "|0";
            }
            return res;
        }

        public static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Task 1: tokenizer + fasad
            Eq("3", Tokenizer.Words("Salom, dunyo!  o'zbek").Count.ToString(), "tok_count");
            Eq("o'zbek", Tokenizer.Words("Salom, dunyo!  o'zbek")[2].Text, "tok_apos_inside");
            Eq("15", Tokenizer.Words("Salom, dunyo!  o'zbek")[2].Start.ToString(), "tok_start");
            Eq("1", Tokenizer.Words("'salom'").Count.ToString(), "tok_edge_apos_excluded");
            Eq("salom", Tokenizer.Words("'salom'")[0].Text, "tok_edge_apos_text");
            Eq("0", Tokenizer.Words("").Count.ToString(), "tok_empty");
            Eq("7|4|dunyo;0|5|Salom", Join(Converter.PlanEdits("Салом, дунё!", Direction.CyrToLat)), "plan_desc_order");
            Eq("", Join(Converter.PlanEdits("123 ...", Direction.CyrToLat)), "plan_no_words");

            // Task 2: eski lotin -> yangi lotin
            var o = Direction.OldToNew;
            Conv(o, "O'zbekiston", "Özbekiston");
            Conv(o, "g'isht", "ğişt");
            Conv(o, "Oʻgʻil", "Öğil");
            Conv(o, "o‘g’il", "öğil");
            Conv(o, "o`rta", "örta");
            Conv(o, "oʼq", "öq");
            Conv(o, "G'ALABA", "ĞALABA");
            Conv(o, "shahar", "şahar");
            Conv(o, "Shahar", "Şahar");
            Conv(o, "SHAHAR", "ŞAHAR");
            Conv(o, "choy", "çoy");
            Conv(o, "CHOY", "ÇOY");
            Conv(o, "ma'no", "maʼno");
            Conv(o, "Is'hoq", "Isʼhoq");
            Conv(o, "tong", "tong");
            Conv(o, "Microsoft", "Microsoft");
            Conv(o, "Windows", "Windows");
            Conv(o, "Men o'zbekman, sen-chi?", "Men özbekman, sen-çi?");
            Conv(o, "Özbekiston şahar", "Özbekiston şahar");

            // Task 3: kirill -> yangi lotin
            var k = Direction.CyrToLat;
            Conv(k, "Ўзбекистон", "Özbekiston");
            Conv(k, "шаҳар", "şahar");
            Conv(k, "чой", "çoy");
            Conv(k, "ғишт", "ğişt");
            Conv(k, "қўл", "qöl");
            Conv(k, "хат", "xat");
            Conv(k, "ҳа", "ha");
            Conv(k, "Ер", "Yer");
            Conv(k, "поезд", "poyezd");
            Conv(k, "мева", "meva");
            Conv(k, "съезд", "syezd");
            Conv(k, "цирк", "sirk");
            Conv(k, "лицей", "litsey");
            Conv(k, "маъно", "maʼno");
            Conv(k, "актёр", "aktyor");
            Conv(k, "компьютер", "kompyuter");
            Conv(k, "Юсуф", "Yusuf");
            Conv(k, "ЯНГИ", "YANGI");
            Conv(k, "ШАҲАР", "ŞAHAR");
            Conv(k, "ЁШЛИК", "YOŞLIK");
            Conv(k, "Ёшлик", "Yoşlik");
            Conv(k, "Я", "Ya");
            Conv(k, "Салом, дунё!", "Salom, dunyo!");
            Conv(k, "Windows 10", "Windows 10");
            Conv(k, "щётка", "şyotka");
            Conv(k, "эълон", "eʼlon");

            // Task 4: lotin -> kirill
            var l = Direction.LatToCyr;
            Conv(l, "Özbekiston", "Ўзбекистон");
            Conv(l, "O'zbekiston", "Ўзбекистон");
            Conv(l, "Oʻzbekiston", "Ўзбекистон");
            Conv(l, "şahar", "шаҳар");
            Conv(l, "shahar", "шаҳар");
            Conv(l, "SHAHAR", "ШАҲАР");
            Conv(l, "ŞAHAR", "ШАҲАР");
            Conv(l, "çoy", "чой");
            Conv(l, "choy", "чой");
            Conv(l, "ğişt", "ғишт");
            Conv(l, "g'isht", "ғишт");
            Conv(l, "ekran", "экран");
            Conv(l, "meva", "мева");
            Conv(l, "yer", "ер");
            Conv(l, "poyezd", "поезд");
            Conv(l, "yoşlik", "ёшлик");
            Conv(l, "YOŞLIK", "ЁШЛИК");
            Conv(l, "Yusuf", "Юсуф");
            Conv(l, "maʼno", "маъно");
            Conv(l, "ma'no", "маъно");
            Conv(l, "Is'hoq", "Исҳоқ");
            Conv(l, "Isʼhoq", "Исҳоқ");
            Conv(l, "ketsa", "кетса");
            Conv(l, "litseyda", "лицейда");
            Conv(l, "Kompyuter", "Компьютер");
            Conv(l, "KONSERT", "КОНЦЕРТ");
            Conv(l, "Microsoft", "Microsoft");
            Conv(l, "Salom, dunyo!", "Салом, дунё!");
            Conv(l, "Ўзбек", "Ўзбек");

            // Task 6 yordamchisi: Word maydon kodlari (\u0013 kod \u0014 natija \u0015) o'zgarmaydi
            string fld = "сайт \u0013 HYPERLINK \"https://dellcom.uz\" \u0014сайт\u0015 ва";
            Eq("45|2|va;39|4|sayt;0|4|sayt", Join(Converter.ExcludeFieldCodes(fld, Converter.PlanEdits(fld, Direction.CyrToLat))), "field_codes_cyr");
            Eq("26|2|ва;20|4|сайт;0|4|сайт", Join(Converter.ExcludeFieldCodes("sayt \u0013 HYPERLINK x \u0014sayt\u0015 va", Converter.PlanEdits("sayt \u0013 HYPERLINK x \u0014sayt\u0015 va", Direction.LatToCyr))), "field_codes_lat");
            Eq("", Join(Converter.ExcludeFieldCodes("\u0013 PAGE \u0013 SET a \u0014\u0015 \u0014", Converter.PlanEdits("\u0013 PAGE \u0013 SET a \u0014\u0015 \u0014", Direction.LatToCyr))), "field_codes_nested");

            // v2.0.0: litsenziya yadrosi (sinov vektori Node crypto bilan imzolangan — server bilan bir xil)
            string pub = "<RSAKeyValue><Modulus>0snBqrTYSvVl682b1fLm7ou88qBv0qwzYkWgZZIP76M9TdDI3Fq19p48O9kRoheu+jABsVRj9hYG4l528LtGwIFLzKV1QflwuKymMONsg59grrNMM8aGBdte24vcsBJlNgoWY2dDLt3PVrmKDgj1OnUSldRfb/DQyIueM0AosEvLnV5adrqFJW6cNoOJUspdfLvJEk665FHkzLPjwIpcpE948Y5F3VLpn2JybUZsTt6nc9nmH3XgKulVP3EZcOhEjmssunA+gtodtRkMBHvk/YebMo0CTtWLUv8p3EP6uZGCaK4mzvA/FMs0P46hB/tGLkbKluQEYGbk+Z7q5l+W6Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
            string pay = "YA1|YA-ABCD-EFGH-JKMN|d1bfaf4aff653cb27984b7d978e51a7d|perpetual|2026-11-22T09:30:00.000Z";
            string sig = "AWpl3ppMYOQz7xObjrHz2FEgsLw+Iyk6IHUPp8hnu91AHrntwrb/h7ZNNWfD1sVjLbmSf5NyCBQXntqyB5DmrpO9wMG+2UDvYobQ3ipS5TBqHwZ2cIl5wnKSBRndhMfggfJeBjf/pRYgv0vy116bH1qOuTFWYhrl8VgLz/4y0fSp0QaVdyuicdaGTE9CyuNMVVcRJMkfBrfcP6DKy1OYs3MPuHlxggkj0a1A39uWzjzCCBtPwlCZXbabyY26KVaOH9B+OV4zsX08PxRnYYCJKFG49kGbGYj1j4tnzEkd7EWP6WSpSkVewDHaPCKNq79gCK6PR/8n4rwIVpDQVHF6CQ==";
            Eq("d1bfaf4aff653cb27984b7d978e51a7d", LicenseCore.HwidFrom("3F2504E0-4F89-11D3-9A0C-0305E82C3301"), "hwid_from_guid");
            Eq("True", LicenseCore.Verify(pay, sig, pub).ToString(), "lic_verify_ok");
            Eq("False", LicenseCore.Verify(pay.Replace("ABCD", "ABCE"), sig, pub).ToString(), "lic_verify_tampered");
            Eq("False", LicenseCore.Verify(pay, "AAAA" + sig.Substring(4), pub).ToString(), "lic_verify_badsig");
            Eq("False", LicenseCore.Verify(pay, "bu base64 emas!", pub).ToString(), "lic_verify_garbage");
            string lk, lh;
            Eq("True", LicenseCore.ParsePayload(pay, out lk, out lh).ToString(), "lic_parse");
            Eq("YA-ABCD-EFGH-JKMN|d1bfaf4aff653cb27984b7d978e51a7d", lk + "|" + lh, "lic_parse_values");
            Eq("False", LicenseCore.ParsePayload("YA2|a|b|perpetual|x", out lk, out lh).ToString(), "lic_parse_version");
            Eq("True", LicenseCore.IsValidFor(pay, sig, pub, "d1bfaf4aff653cb27984b7d978e51a7d").ToString(), "lic_valid_for_pc");
            Eq("False", LicenseCore.IsValidFor(pay, sig, pub, "00000000000000000000000000000000").ToString(), "lic_other_pc");
            var t0 = new DateTime(2026, 11, 22, 10, 0, 0, DateTimeKind.Utc);
            Eq("7", LicenseCore.TrialDaysLeft(t0, t0).ToString(), "trial_7");
            Eq("1", LicenseCore.TrialDaysLeft(t0, t0.AddDays(6.5)).ToString(), "trial_1");
            Eq("0", LicenseCore.TrialDaysLeft(t0, t0.AddDays(7.1)).ToString(), "trial_0");
            Eq("7", LicenseCore.TrialDaysLeft(t0, t0.AddDays(-3)).ToString(), "trial_clock_back");
            Eq("YA-ABCD-EFGH-JKMN", LicenseCore.NormKey(" ya abcd-efgh jkmn "), "normkey");
            Eq("", LicenseCore.NormKey("YA-ABCD-EFGH-JKM0"), "normkey_bad");
            var js = MiniJson.Parse("{\"status\":\"active\",\"price\":15000,\"ok\":true,\"n\":null,\"license\":{\"payload\":\"a|b\\u00f6\",\"sig\":\"x\"},\"arr\":[1,\"s\"],\"msg\":\"Kalit \\\"topilmadi\\\"\\n\"}") as System.Collections.Generic.Dictionary<string, object>;
            Eq("active|15000|True||a|b\u00f6|2|Kalit \"topilmadi\"\n", js["status"] + "|" + js["price"] + "|" + js["ok"] + "|" + js["n"] + "|" + ((System.Collections.Generic.Dictionary<string, object>)js["license"])["payload"] + "|" + ((System.Collections.Generic.List<object>)js["arr"]).Count + "|" + js["msg"], "json_parse");
            Eq("{\"key\":\"a\\\"b\",\"n\":\"\\u00f6\\n\"}", MiniJson.Obj("key", "a\"b", "n", "\u00f6\n"), "json_obj");
            Eq("null", (MiniJson.Parse("{bad") == null ? "null" : "x"), "json_bad");


            // v3.0.0: so'z oxiridagi o' / g'
            Conv(o, "tog'", "toğ");
            Conv(o, "Bog', tog' va o' ", "Boğ, toğ va ö ");
            Conv(o, "'salom'", "'salom'");
            Conv(l, "tog'", "тоғ");
            Conv(k, "тоғ", "toğ");

            // v3.0.0: avto-tuzatish mantiqi (AutoEngine)
            Eq("o'zbek|1|özbek|6", Type("o'zbek "), "auto_basic");
            Eq("bog',|1|boğ,|5", Type("bog', "), "auto_comma_final_g");
            Eq("Shahar|1|Şahar|6", Type("Shahar "), "auto_case");
            Eq("salom|0", Type("salom "), "auto_nochange");
            Eq("chat|0", Type("chat "), "auto_builtin_exc");
            Eq("Windows|0", Type("Windows "), "auto_foreign");
            Eq("shoh.uz|0", Type("shoh.uz "), "auto_domain");
            Eq("shoh@mail.ru|0", Type("shoh@mail.ru "), "auto_email");
            Eq("ash12|0", Type("ash12 "), "auto_digits");
            Eq("шаҳар|0", Type("шаҳар "), "auto_cyr");
            Eq("ashot|0", Type("ashot\n"), "auto_enter_first_word_password_guard");
            Eq("choy|1|çoy|4", Type("salom choy\n"), "auto_enter_after_space");
            Eq("ashot|0", Type("salom choy\nashot\n"), "auto_enter_guard_resets_after_enter");
            Eq("ashot|0", Type("Ali Valiyev\tashot\n"), "auto_tab_then_password");
            Eq("kosh|1|koş|4", Type("kosx\bh "), "auto_backspace_inside");
            Eq("|0", Type("ab \b\bsh "), "auto_backspace_into_prev_chunk");
            {
                var en = new AutoEngine(); string added = "";
                en.ExceptionAdded = w => added = w;
                foreach (char c in "shopa") en.Char(c);
                var r = en.End(Ender.Space);
                Eq("Replace|6", r.Kind + "|" + (r.Backspaces + 1), "auto_undo_pre");
                // v3.2.2: 1-2 marta qaytarish istisnoga solmaydi, 3-martada tushadi
                string counted = "";
                en.UndoCounted = (w, n) => counted += w + n + ";";
                var u = en.Backspace();
                Eq("Undo|5|shopa|shopa1;|", u.Kind + "|" + u.Backspaces + "|" + u.Text + "|" + counted + "|" + added, "auto_undo_1_not_exception");
                Eq("False", en.IsException("shopa").ToString(), "auto_undo_1_isexc");
                en.End(Ender.Space); // qaytarishdan keyin bo'lak buzilgan - bo'sh joy bilan tozalanadi
                foreach (char c in "shopa") en.Char(c);
                Eq("Replace", en.End(Ender.Space).Kind.ToString(), "auto_undo_1_still_converts");
                en.Backspace(); // 2-qaytarish
                en.End(Ender.Space);
                Eq("False|2", en.IsException("shopa") + "|" + en.UndoCount("shopa"), "auto_undo_2_not_exception");
                foreach (char c in "shopa") en.Char(c);
                en.End(Ender.Space); en.Backspace(); // 3-qaytarish
                en.End(Ender.Space);
                en.End(Ender.Space);
                Eq("shopa|True|0", added + "|" + en.IsException("shopa") + "|" + en.UndoCount("shopa"), "auto_undo_3_exception");
                foreach (char c in "shopa") en.Char(c);
                Eq("None", en.End(Ender.Space).Kind.ToString(), "auto_undo_remembered");
                // 2 marta qaytarib, dastur qayta yoqilgach (hisob yuklanadi) yana 1 marta — istisno
                {
                    var e2 = new AutoEngine(); string add2 = "";
                    e2.ExceptionAdded = w => add2 = w;
                    e2.SetUndoCount("choyxona", 3); // oldingi seanslarda jami 3 marta qaytarilgan
                    foreach (char c in "choyxona") e2.Char(c);
                    e2.End(Ender.Space); e2.Backspace();
                    Eq("choyxona|True", add2 + "|" + e2.IsException("choyxona"), "auto_undo_2_then_later_1");
                    // kichikroq saqlangan son mavjud hisobni kamaytirmaydi
                    var e3 = new AutoEngine(); e3.SetUndoCount("kosh", 2); e3.SetUndoCount("kosh", 1);
                    Eq("2", e3.UndoCount("kosh").ToString(), "auto_setcount_keeps_max");
                    // 2 marta qaytarish, so'z qabul qilinadi (yozishda davom etildi), keyinroq yana 2 marta -> 4-sida istisno
                    var e4 = new AutoEngine(); string add4 = "";
                    e4.ExceptionAdded = w => add4 = w;
                    Action<string, bool> undoOnce = (word, accept) =>
                    {
                        foreach (char c in word) e4.Char(c);
                        e4.End(Ender.Space);
                        if (accept) { e4.Char('x'); e4.End(Ender.Space); }
                        else { e4.Backspace(); e4.End(Ender.Space); }
                    };
                    undoOnce("choyxona", false); undoOnce("choyxona", false); // 2 marta
                    Eq("False|2", e4.IsException("choyxona") + "|" + e4.UndoCount("choyxona"), "auto_2x_not_exception");
                    undoOnce("choyxona", true); // qabul qilindi: ketma-ket seriya uzildi
                    undoOnce("choyxona", false); // jami 3, seriya 1
                    Eq("False|3", e4.IsException("choyxona") + "|" + e4.UndoCount("choyxona"), "auto_2_then_1_not_exception");
                    undoOnce("choyxona", false); // jami 4
                    Eq("choyxona|True", add4 + "|" + e4.IsException("choyxona"), "auto_2_plus_2_exception");
                }
                foreach (char c in "bog'") en.Char(c);
                en.End(Ender.Space); en.Backspace(); en.End(Ender.Space);
                foreach (char c in "bog'") en.Char(c);
                en.End(Ender.Space); en.Backspace(); en.End(Ender.Space);
                Eq("False", en.IsException("bog").ToString(), "auto_undo_trailing_apos_2");
                foreach (char c in "bog'") en.Char(c);
                en.End(Ender.Space); en.Backspace(); en.End(Ender.Space);
                Eq("True", en.IsException("bog").ToString(), "auto_undo_trailing_apos");
                foreach (char c in "choy") en.Char(c);
                en.End(Ender.Space); en.Char('x');
                Eq("None", en.Backspace().Kind.ToString(), "auto_no_undo_after_typing");
            }

            // v3.4.0: klaviaturada ʻ / ʼ / ‘ / ’ yozilganda ham avto-tuzatish ishlaydi
            Eq("Oʻzbekiston|1|Özbekiston|11", Type("Oʻzbekiston "), "auto_uz_okina");
            Eq("oʻzbekiston|1|özbekiston|11", Type("oʻzbekiston "), "auto_uz_okina_lower");
            Eq("Oʼzbekiston|1|Özbekiston|11", Type("Oʼzbekiston "), "auto_uz_tutuq");
            Eq("O’zbekiston|1|Özbekiston|11", Type("O’zbekiston "), "auto_uz_curly");
            Eq("O'zbekiston|1|Özbekiston|11", Type("O'zbekiston "), "auto_uz_straight");
            Eq("bogʻ|1|boğ|4", Type("bogʻ "), "auto_bog_okina");
            Eq("Привет|0", Type("Привет "), "auto_cyr_untouched");
            // v3.4.0: apostrof tuzatish (harflar o'zgarmaydi, faqat belgi)
            {
                var a = Direction.Apostrophe;
                Conv(a, "o'zbek", "oʻzbek");
                Conv(a, "g`alla", "gʻalla");
                Conv(a, "O’zbekiston G'oya", "Oʻzbekiston Gʻoya");
                Conv(a, "ma'no ta`lim e’lon", "maʼno taʼlim eʼlon");
                Conv(a, "Is'hoq", "Isʼhoq");
                Conv(a, "tog' bog` o'", "togʻ bogʻ oʻ");
                Conv(a, "oʻzbek maʼno", "oʻzbek maʼno");            // allaqachon to'g'ri
                Conv(a, "Microsoft's Windows's", "Microsoft's Windows's"); // chet so'z
                Conv(a, "shahar choy", "shahar choy");                // apostrofsiz matn o'zgarmaydi
                Conv(a, "Salom, 'dunyo' !", "Salom, 'dunyoʻ !");     // ma'lum cheklov: o/g dan keyingi yopuvchi ' so'zga kiradi (v3.0.0 tokenizeri bilan bir xil)
                Conv(a, "Salom, 'ali' !", "Salom, 'ali' !");          // boshqa harfdan keyingi qo'shtirnoq so'zga kirmaydi
                Conv(a, "öz ğalla", "öz ğalla");                      // yangi lotin
                Eq("0", Converter.PlanEdits("oʻzbek maʼno", a).Count.ToString(), "apos_plan_noop");
                Eq("2", Converter.PlanEdits("o'zbek ma'no", a).Count.ToString(), "apos_plan_count");
                Eq("7|5|maʼno;0|6|oʻzbek", Join(Converter.PlanEdits("o'zbek ma'no", a)), "apos_plan_order");
            }

            // v3.4.0: rasmiy format — talab jadvali (Word'siz, sof mantiq)
            {
                Func<FormatState> good = delegate
                {
                    return new FormatState
                    {
                        PageWidthPt = OfficialFormat.MmToPt(210), PageHeightPt = OfficialFormat.MmToPt(297), Portrait = true,
                        LeftPt = OfficialFormat.MmToPt(30), TopPt = OfficialFormat.MmToPt(20),
                        RightPt = OfficialFormat.MmToPt(20), BottomPt = OfficialFormat.MmToPt(20),
                        FontName = "Times New Roman", FontSizePt = 14, IndentPt = OfficialFormat.CmToPt(1.27),
                        SingleSpacing = true, Pages = 2, HasPageNumber = true
                    };
                };
                Eq("30", Math.Round(OfficialFormat.PtToMm(OfficialFormat.MmToPt(30))).ToString(), "fmt_mm_roundtrip");
                Eq("36", Math.Round(OfficialFormat.CmToPt(1.27)).ToString(), "fmt_indent_pt");
                var ok = OfficialFormat.Check(good());
                Eq("11", ok.Count.ToString(), "fmt_rows");
                Eq("0", OfficialFormat.Mismatches(ok).ToString(), "fmt_all_ok");

                var bad = good();
                bad.LeftPt = OfficialFormat.MmToPt(25); bad.FontName = "Calibri"; bad.FontSizePt = 11;
                bad.IndentPt = 0; bad.SingleSpacing = false; bad.HasPageNumber = false; bad.Portrait = false;
                Eq("7", OfficialFormat.Mismatches(OfficialFormat.Check(bad)).ToString(), "fmt_mismatch_count");
                Eq("25 mm", OfficialFormat.Check(bad)[2].Current, "fmt_left_current");

                var mixed = good(); mixed.FontName = ""; mixed.FontSizePt = double.NaN; mixed.IndentPt = double.NaN;
                Eq("3", OfficialFormat.Mismatches(OfficialFormat.Check(mixed)).ToString(), "fmt_mixed");
                Eq("aralash", OfficialFormat.Check(mixed)[6].Current, "fmt_mixed_font");

                var one = good(); one.Pages = 1; one.HasPageNumber = false;
                var oneRows = OfficialFormat.Check(one);
                Eq("0", OfficialFormat.Mismatches(oneRows).ToString(), "fmt_onepage_nopagenum_ok");
                Eq("True", oneRows[oneRows.Count - 1].NotNeeded.ToString(), "fmt_onepage_not_needed");

                var landscapeA4 = good(); landscapeA4.PageWidthPt = OfficialFormat.MmToPt(297); landscapeA4.PageHeightPt = OfficialFormat.MmToPt(210); landscapeA4.Portrait = false;
                Eq("1", OfficialFormat.Mismatches(OfficialFormat.Check(landscapeA4)).ToString(), "fmt_landscape_only_orientation");

                var letter = good(); letter.PageWidthPt = 612; letter.PageHeightPt = 792;
                Eq("1", OfficialFormat.Mismatches(OfficialFormat.Check(letter)).ToString(), "fmt_letter");
                Eq("216×279 mm", OfficialFormat.Check(letter)[0].Current, "fmt_letter_name");
            }

            Console.WriteLine("OK: " + passes + ", FAIL: " + fails);
            return fails == 0 ? 0 : 1;
        }
    }
}
