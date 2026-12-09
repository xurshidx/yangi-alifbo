using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using YangiAlifbo.Core;

namespace YangiAlifbo.Office
{
    /// <summary>v3.4.0: Word hujjatini rasmiy formatga keltirish (qiymatlar — Core/OfficialFormat.cs).</summary>
    public class OfficialFormatWord
    {
        const int wdOrientPortrait = 0;
        const int wdPaperA4 = 7;
        const int wdLineSpaceSingle = 0;
        const int wdAlignLeft = 0, wdAlignCenter = 1, wdAlignJustify = 3;
        const int wdFieldPage = 33;
        const int wdHeaderFooterPrimary = 1;
        const int wdCollapseStart = 1;
        const int wdStatisticPages = 2;
        const int wdWithInTable = 12;
        const int wdOutlineLevelBodyText = 10;
        const int wdNoListNumbering = 0;
        const double Mixed = 9999000; // wdUndefined = 9999999

        /// <summary>Sahifa raqami qo'yilmagan sabab (bo'sh emas sarlavha).</summary>
        public bool PageNumberSkipped;
        /// <summary>Oldingi (o'zgartirishdan avvalgi) holat jadvali.</summary>
        public List<FormatRow> Before;
        /// <summary>O'zgartirishdan keyingi talabga mos kelmaganlar (0 bo'lishi kerak).</summary>
        public int RemainingMismatches;

        static double Num(object v)
        {
            double d;
            try { d = System.Convert.ToDouble(v); } catch { return double.NaN; }
            return d >= Mixed ? double.NaN : d;
        }

        /// <summary>Kegli/oralig'i/oldindan ro'yxatda yozilganmi — body-text paragraf (sarlavha, ro'yxat, jadval, o'rtadagi matn emas).</summary>
        static bool IsBody(dynamic p)
        {
            try
            {
                int al = (int)p.Alignment;
                if (al != wdAlignLeft && al != wdAlignJustify) return false;
                if ((int)p.OutlineLevel != wdOutlineLevelBodyText) return false;
                dynamic r = p.Range;
                string t = (string)r.Text;
                if (t == null || t.Trim().Length < 2) return false;
                if ((int)r.ListFormat.ListType != wdNoListNumbering) return false;
                if ((bool)r.Information(wdWithInTable)) return false;
                return true;
            }
            catch { return false; }
        }

        static FormatState PageState(dynamic ps)
        {
            var s = new FormatState();
            s.PageWidthPt = Num(ps.PageWidth); s.PageHeightPt = Num(ps.PageHeight);
            s.Portrait = (int)ps.Orientation == wdOrientPortrait;
            s.LeftPt = Num(ps.LeftMargin); s.TopPt = Num(ps.TopMargin);
            s.RightPt = Num(ps.RightMargin); s.BottomPt = Num(ps.BottomMargin);
            return s;
        }

        static bool PageOk(FormatState s)
        {
            foreach (var r in OfficialFormat.Check(s))
            {
                if (r.Name.StartsWith("Qog") || r.Name.StartsWith("Sahifa yo") || r.Name.EndsWith("hoshiya")) { if (!r.Ok) return false; }
            }
            return true;
        }

        bool HasPageNumber(dynamic doc)
        {
            try
            {
                dynamic sec = doc.Sections.Item(1);
                if ((int)sec.PageSetup.DifferentFirstPageHeaderFooter == 0) return false;
                dynamic hdr = sec.Headers.Item(wdHeaderFooterPrimary);
                foreach (dynamic f in hdr.Range.Fields)
                    if ((int)f.Type == wdFieldPage) return (int)hdr.Range.ParagraphFormat.Alignment == wdAlignCenter;
            }
            catch { }
            return false;
        }

        public FormatState Read(dynamic doc)
        {
            // Sahifa: birinchi talabga mos kelmagan bo'lim (bo'lmasa — oxirgisi)
            FormatState s = null;
            foreach (dynamic sec in doc.Sections)
            {
                var ps = PageState(sec.PageSetup);
                s = ps;
                if (!PageOk(ps)) break;
            }
            if (s == null) s = new FormatState();

            dynamic content = doc.Content;
            string fn = null;
            try { fn = (string)content.Font.Name; } catch { }
            s.FontName = fn;
            s.FontSizePt = Num(content.Font.Size);
            s.SingleSpacing = Num(content.ParagraphFormat.LineSpacingRule) == wdLineSpaceSingle;

            // Satr boshi faqat oddiy matn paragraflarida tekshiriladi
            double target = OfficialFormat.CmToPt(OfficialFormat.IndentCm);
            double indent = double.NaN; bool any = false;
            foreach (dynamic p in doc.Paragraphs)
            {
                if (!IsBody(p)) continue;
                any = true;
                double v = Num(p.FirstLineIndent);
                indent = v;
                if (double.IsNaN(v) || Math.Abs(v - target) > 1.0) break; // birinchi mos kelmagani yetarli
            }
            s.IndentPt = any ? indent : target;

            try { s.Pages = (int)doc.ComputeStatistics(wdStatisticPages, false); } catch { s.Pages = 1; }
            s.HasPageNumber = HasPageNumber(doc);
            return s;
        }

        /// <summary>Hujjatni rasmiy formatga keltiradi. Hujjat ochiq bo'lmasa false.</summary>
        public bool Apply(dynamic app)
        {
            if ((int)app.Documents.Count == 0) return false;
            dynamic doc = app.ActiveDocument;

            bool screen = true;
            try { screen = (bool)app.ScreenUpdating; app.ScreenUpdating = false; } catch { }
            bool undo = false;
            try { app.UndoRecord.StartCustomRecord("Yangi Alifbo"); undo = true; } catch { } // Word 2007 da yo'q
            try
            {
                Before = OfficialFormat.Check(Read(doc));
                PageNumberSkipped = false;

                // 1. Sahifa
                foreach (dynamic sec in doc.Sections)
                {
                    dynamic ps = sec.PageSetup;
                    ps.Orientation = wdOrientPortrait;
                    ps.PaperSize = wdPaperA4;
                    ps.LeftMargin = (float)OfficialFormat.MmToPt(OfficialFormat.LeftMm);
                    ps.RightMargin = (float)OfficialFormat.MmToPt(OfficialFormat.RightMm);
                    ps.TopMargin = (float)OfficialFormat.MmToPt(OfficialFormat.TopMm);
                    ps.BottomMargin = (float)OfficialFormat.MmToPt(OfficialFormat.BottomMm);
                }

                // 2. Shrift va qator oralig'i (asosiy matn)
                dynamic content = doc.Content;
                content.Font.Name = OfficialFormat.FontName;
                content.Font.Size = (float)OfficialFormat.FontSizePt;
                content.ParagraphFormat.LineSpacingRule = wdLineSpaceSingle;

                // 3. Satr boshi — faqat oddiy matn paragraflari
                float indent = (float)OfficialFormat.CmToPt(OfficialFormat.IndentCm);
                foreach (dynamic p in doc.Paragraphs)
                    if (IsBody(p)) p.FirstLineIndent = indent;

                // 4. Sahifa raqami: yuqorida o'rtada, 2-betdan (1 betli hujjatda kerak emas)
                int pages = 1;
                try { pages = (int)doc.ComputeStatistics(wdStatisticPages, false); } catch { }
                if (pages > 1) EnsurePageNumber(doc);

                RemainingMismatches = OfficialFormat.Mismatches(OfficialFormat.Check(Read(doc)));
                return true;
            }
            finally
            {
                if (undo) { try { app.UndoRecord.EndCustomRecord(); } catch { } }
                try { app.ScreenUpdating = screen; } catch { }
            }
        }

        void EnsurePageNumber(dynamic doc)
        {
            int idx = 0;
            foreach (dynamic sec in doc.Sections)
            {
                idx++;
                try
                {
                    sec.PageSetup.DifferentFirstPageHeaderFooter = -1; // True
                    dynamic hdr = sec.Headers.Item(wdHeaderFooterPrimary);
                    if (idx > 1)
                    {
                        bool linked = false;
                        try { linked = (bool)hdr.LinkToPrevious; } catch { }
                        if (linked) continue; // oldingi bo'limdan meros
                    }
                    dynamic rng = hdr.Range;
                    bool has = false;
                    foreach (dynamic f in rng.Fields)
                        if ((int)f.Type == wdFieldPage) { has = true; break; }
                    if (has) { rng.ParagraphFormat.Alignment = wdAlignCenter; continue; }
                    string txt = ((string)rng.Text ?? "").Replace("\r", "").Replace("\a", "").Trim();
                    if (txt.Length > 0) { PageNumberSkipped = true; continue; } // sarlavhada boshqa matn bor — tegilmaydi
                    rng.ParagraphFormat.Alignment = wdAlignCenter;
                    dynamic start = hdr.Range;
                    start.Collapse(wdCollapseStart);
                    hdr.Range.Fields.Add(start, wdFieldPage);
                }
                catch (Exception e) { Connect.Log("Sahifa raqami xato: " + e.Message); PageNumberSkipped = true; }
            }
        }

        /// <summary>Natija oynasi: oldin / talab / natija.</summary>
        public void ShowReport()
        {
            Func<string, string> u = delegate(string s) { return Converter.ConvertText(s, Direction.OldToNew); };
            using (var f = new Form())
            {
                f.Text = Connect.Title + " — " + u("Rasmiy format");
                f.StartPosition = FormStartPosition.CenterScreen;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false; f.MinimizeBox = false;
                f.ClientSize = new Size(700, 420);

                var head = new Label();
                int changed = 0;
                foreach (var r in Before) if (!r.Ok) changed++;
                head.Text = u(RemainingMismatches == 0
                    ? "Hujjat rasmiy formatga keltirildi. O'zgartirilgan ko'rsatkichlar: " + changed
                    : "Hujjat qisman keltirildi. Moslanmagan ko'rsatkichlar: " + RemainingMismatches);
                head.Font = new Font(f.Font, FontStyle.Bold);
                head.SetBounds(12, 10, 676, 22);
                f.Controls.Add(head);

                var lv = new ListView();
                lv.View = View.Details; lv.FullRowSelect = true; lv.GridLines = true; lv.HideSelection = true;
                lv.Columns.Add(u("Ko'rsatkich"), 200);
                lv.Columns.Add(u("Oldin"), 160);
                lv.Columns.Add(u("Talab"), 200);
                lv.Columns.Add(u("Natija"), 110);
                foreach (var r in Before)
                {
                    string res = r.NotNeeded ? "Shart emas" : (r.Ok ? "Mos edi" : "O'zgartirildi");
                    var it = new ListViewItem(u(r.Name));
                    it.SubItems.Add(u(r.Current));
                    it.SubItems.Add(u(r.Required));
                    it.SubItems.Add(u(res));
                    if (!r.Ok) it.ForeColor = Color.FromArgb(0xB3, 0x4A, 0x00);
                    lv.Items.Add(it);
                }
                lv.SetBounds(12, 38, 676, 300);
                f.Controls.Add(lv);

                var note = new Label();
                string n = "Bekor qilish: Ctrl+Z (Word 2007 da bir necha marta bosish kerak bo'lishi mumkin).";
                if (PageNumberSkipped) n = "Sahifa raqami qo'yilmadi: yuqori kolontitulda boshqa matn bor.\n" + n;
                note.Text = u(n);
                note.SetBounds(12, 346, 676, 38);
                f.Controls.Add(note);

                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK };
                ok.SetBounds(598, 386, 90, 28);
                f.Controls.Add(ok);
                f.AcceptButton = ok;
                f.ShowDialog();
            }
        }
    }
}
