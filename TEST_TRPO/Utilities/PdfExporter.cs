using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;
using TEST_TRPO.Models;
using System.IO;
using System.Linq;

namespace TEST_TRPO.Utilities
{
    public static class PdfExporter
    {
        // Цвета — ЯВНО ЧЁРНЫЙ для текста
        private static readonly XColor Green = XColor.FromArgb(0x2C5F2D);
        private static readonly XColor Gold = XColor.FromArgb(0xC6A15B);
        private static readonly XColor Black = XColors.Black;
        private static readonly XColor GreenIncome = XColor.FromArgb(0x2E7D32);
        private static readonly XColor RedExpense = XColor.FromArgb(0xC62828);

        private static XFont F14B = new XFont("Arial", 14, XFontStyle.Bold);
        private static XFont F10 = new XFont("Arial", 10, XFontStyle.Regular);
        private static XFont F10B = new XFont("Arial", 10, XFontStyle.Bold);
        private static XFont F9 = new XFont("Arial", 9, XFontStyle.Regular);
        private static XFont F9B = new XFont("Arial", 9, XFontStyle.Bold);
        private static XFont F8 = new XFont("Arial", 8, XFontStyle.Regular);
        private static XFont F8B = new XFont("Arial", 8, XFontStyle.Bold);
        private static XFont F7 = new XFont("Arial", 7, XFontStyle.Regular);

        public static byte[] ExportClientsToPdf(IEnumerable<Client> clients)
        {
            var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);
            double x = 25, y = 25, w = page.Width - 50;

            // Заголовок
            gfx.DrawRectangle(new XSolidBrush(Gold), x, y, w, 4);
            gfx.DrawString("Клиентская база", F14B, new XSolidBrush(Green), x, y + 22);
            gfx.DrawString($"Дата: {DateTime.Now:dd.MM.yyyy}", F9, new XSolidBrush(XColor.FromArgb(0x888888)), x, y + 36);
            gfx.DrawLine(new XPen(Green, 1), x, y + 46, x + w, y + 46);
            y += 60;

            double[] cw = { 28, 200, 130, 110 };
            y = DrawHdr(gfx, x, y, new[] { "№", "ФИО", "Паспорт", "Телефон" }, cw, Gold);

            int n = 1;
            foreach (var c in clients)
            {
                if (y > page.Height - 30) { page = doc.AddPage(); page.Size = PdfSharpCore.PageSize.A4; gfx = XGraphics.FromPdfPage(page); y = 25; y = DrawHdr(gfx, x, y, new[] { "№", "ФИО", "Паспорт", "Телефон" }, cw, Gold); }
                if (n % 2 == 0) gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0xF2F2F2)), x, y, cw.Sum(), 16);
                gfx.DrawRectangle(new XPen(XColor.FromArgb(0xDDDDDD), 0.3), x, y, cw.Sum(), 16);
                double cx = x;
                gfx.DrawString(n.ToString(), F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[0];
                gfx.DrawString(c.FullName, F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[1];
                gfx.DrawString(c.Pasport, F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[2];
                gfx.DrawString(c.Phone, F8, new XSolidBrush(Black), cx + 3, y + 10);
                y += 18; n++;
            }
            y += 8;
            gfx.DrawString($"Всего: {clients.Count()}", F10B, new XSolidBrush(Green), x, y);

            var ms = new MemoryStream(); doc.Save(ms); return ms.ToArray();
        }

        public static byte[] ExportPoliciesToPdf(IEnumerable<Policy> policies)
        {
            var doc = new PdfDocument();

            // СТРАНИЦА 1 — ТАБЛИЦА
            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            page.Orientation = PdfSharpCore.PageOrientation.Landscape;
            var gfx = XGraphics.FromPdfPage(page);
            double x = 15, y = 20, w = page.Width - 30;

            gfx.DrawRectangle(new XSolidBrush(Gold), x, y, w, 4);
            gfx.DrawString("Реестр полисов", F14B, new XSolidBrush(Green), x, y + 22);
            gfx.DrawString($"Дата: {DateTime.Now:dd.MM.yyyy}", F9, new XSolidBrush(XColor.FromArgb(0x888888)), x, y + 36);
            gfx.DrawLine(new XPen(Green, 1), x, y + 46, x + w, y + 46);
            y += 60;

            double[] cw = { 28, 78, 72, 72, 72, 80, 100 };
            y = DrawHdr(gfx, x, y, new[] { "№", "Номер", "Заключ.", "Начало", "Оконч.", "Сумма", "Клиент" }, cw, Gold);

            int n = 1; decimal total = 0;
            foreach (var p in policies)
            {
                if (y > page.Height - 40) { page = doc.AddPage(); page.Size = PdfSharpCore.PageSize.A4; page.Orientation = PdfSharpCore.PageOrientation.Landscape; gfx = XGraphics.FromPdfPage(page); y = 20; y = DrawHdr(gfx, x, y, new[] { "№", "Номер", "Заключ.", "Начало", "Оконч.", "Сумма", "Клиент" }, cw, Gold); }
                if (n % 2 == 0) gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0xF2F2F2)), x, y, cw.Sum(), 16);
                gfx.DrawRectangle(new XPen(XColor.FromArgb(0xDDDDDD), 0.3), x, y, cw.Sum(), 16);
                double cx = x;
                gfx.DrawString(n.ToString(), F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[0];
                gfx.DrawString(p.PolicyNumber, F8B, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[1];
                gfx.DrawString(p.ConclusionDate?.ToString("dd.MM.yyyy") ?? "", F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[2];
                gfx.DrawString(p.StartDate.ToString("dd.MM.yyyy"), F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[3];
                gfx.DrawString(p.EndDate?.ToString("dd.MM.yyyy") ?? "н.в.", F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[4];
                gfx.DrawString($"{p.InsuranceSum:0.00}", F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[5];
                gfx.DrawString(p.Client?.FullName ?? "", F8, new XSolidBrush(Black), cx + 3, y + 10);
                total += p.InsuranceSum; y += 18; n++;
            }
            y += 8;
            gfx.DrawString($"ИТОГО: {total:0.00} | Всего: {policies.Count()}", F10B, new XSolidBrush(Green), x + 200, y);

            // СТРАНИЦА 2 — ГРАФИК
            page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            gfx = XGraphics.FromPdfPage(page);
            double cl = 30, ct = 25, cw2 = page.Width - 60;

            gfx.DrawRectangle(new XSolidBrush(Gold), cl, ct, cw2, 4);
            gfx.DrawString("Диаграмма: суммы по клиентам", F14B, new XSolidBrush(Green), cl, ct + 22);
            ct += 55;

            // Данные для графика
            var data = policies
                .GroupBy(p => p.Client?.FullName ?? "Не указан")
                .Select(g => new { Name = g.Key, Sum = (double)g.Sum(p => p.InsuranceSum) })
                .OrderByDescending(d => d.Sum)
                .Take(8)
                .ToList();

            if (data.Count > 0)
            {
                double maxVal = data.Max(d => d.Sum);
                double barAreaTop = ct;
                double barAreaH = page.Height - 160;
                double barAreaW = cw2 - 80;
                double barAreaLeft = cl + 60;
                double barW = barAreaW / (data.Count * 2 + 1);

                // Фон
                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0xF8F8F8)), barAreaLeft, barAreaTop, barAreaW, barAreaH);
                gfx.DrawRectangle(new XPen(Green, 0.5), barAreaLeft, barAreaTop, barAreaW, barAreaH);

                // Сетка
                for (int i = 0; i <= 4; i++)
                {
                    double gy = barAreaTop + (barAreaH / 4) * i;
                    gfx.DrawLine(new XPen(XColor.FromArgb(0xDDDDDD), 0.3), barAreaLeft, gy, barAreaLeft + barAreaW, gy);
                    gfx.DrawString($"{maxVal * (4 - i) / 4:0}", F7, new XSolidBrush(XColor.FromArgb(0x888888)), barAreaLeft - 42, gy + 2);
                }

                // Столбцы
                XColor[] colors = { Green, Gold, GreenIncome, RedExpense, XColor.FromArgb(0x3F51B5), XColor.FromArgb(0xFF9800), XColor.FromArgb(0x9C27B0), XColor.FromArgb(0x009688) };
                for (int i = 0; i < data.Count; i++)
                {
                    double barH = (data[i].Sum / maxVal) * barAreaH;
                    double barX = barAreaLeft + (barW * 2) * i + barW * 0.5;
                    gfx.DrawRectangle(new XSolidBrush(colors[i % colors.Length]), barX, barAreaTop + barAreaH - barH, barW, barH);

                    // Подпись снизу
                    string label = data[i].Name.Length > 12 ? data[i].Name.Substring(0, 12) + "..." : data[i].Name;
                    gfx.DrawString(label, F7, new XSolidBrush(Black), barX - 5, barAreaTop + barAreaH + 8);
                    gfx.DrawString($"{data[i].Sum:0}", F7, new XSolidBrush(Black), barX - 5, barAreaTop + barAreaH + 18);
                }
            }

            var ms = new MemoryStream(); doc.Save(ms); return ms.ToArray();
        }

        public static byte[] ExportTransactionsToPdf(IEnumerable<FinancialTransaction> transactions)
        {
            var doc = new PdfDocument();

            // СТРАНИЦА 1 — ТАБЛИЦА
            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            page.Orientation = PdfSharpCore.PageOrientation.Landscape;
            var gfx = XGraphics.FromPdfPage(page);
            double x = 15, y = 20, w = page.Width - 30;

            gfx.DrawRectangle(new XSolidBrush(Gold), x, y, w, 4);
            gfx.DrawString("Финансовые отчеты", F14B, new XSolidBrush(Green), x, y + 22);
            gfx.DrawString($"Дата: {DateTime.Now:dd.MM.yyyy}", F9, new XSolidBrush(XColor.FromArgb(0x888888)), x, y + 36);
            gfx.DrawLine(new XPen(Green, 1), x, y + 46, x + w, y + 46);
            y += 60;

            double[] cw = { 28, 90, 90, 90, 100 };
            y = DrawHdr(gfx, x, y, new[] { "№", "Тип", "Сумма", "Дата", "Договор" }, cw, Gold);

            int n = 1; decimal inc = 0, exp = 0;
            foreach (var t in transactions)
            {
                if (y > page.Height - 90) { page = doc.AddPage(); page.Size = PdfSharpCore.PageSize.A4; page.Orientation = PdfSharpCore.PageOrientation.Landscape; gfx = XGraphics.FromPdfPage(page); y = 20; y = DrawHdr(gfx, x, y, new[] { "№", "Тип", "Сумма", "Дата", "Договор" }, cw, Gold); }
                string ts = t.TransactionType == "Приход" ? "Приход" : "Расход";
                var tc = t.TransactionType == "Приход" ? new XSolidBrush(GreenIncome) : new XSolidBrush(RedExpense);
                if (n % 2 == 0) gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0xF2F2F2)), x, y, cw.Sum(), 16);
                gfx.DrawRectangle(new XPen(XColor.FromArgb(0xDDDDDD), 0.3), x, y, cw.Sum(), 16);
                double cx = x;
                gfx.DrawString(n.ToString(), F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[0];
                gfx.DrawString(ts, F8B, tc, cx + 3, y + 10);
                if (t.TransactionType == "Приход") inc += t.Amount; else exp += t.Amount;
                cx += cw[1];
                gfx.DrawString($"{t.Amount:0.00}", F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[2];
                gfx.DrawString(t.TransactionDate.ToString("dd.MM.yyyy"), F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[3];
                gfx.DrawString(t.Contract?.ContractNumber ?? "", F8, new XSolidBrush(Black), cx + 3, y + 10);
                y += 18; n++;
            }

            y += 8;
            gfx.DrawString($"ПРИХОД: {inc:0.00}", F10B, new XSolidBrush(GreenIncome), x + 140, y);
            y += 15;
            gfx.DrawString($"РАСХОД: {exp:0.00}", F10B, new XSolidBrush(RedExpense), x + 140, y);
            y += 18;
            var bal = inc - exp;
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0xE0F0E0)), x + 140, y - 3, 140, 18);
            gfx.DrawString($"БАЛАНС: {bal:0.00}", F10B, new XSolidBrush(Green), x + 145, y + 10);

            // СТРАНИЦА 2 — ГРАФИК
            page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            gfx = XGraphics.FromPdfPage(page);
            double cl = 30, ct = 25, cw2 = page.Width - 60;

            gfx.DrawRectangle(new XSolidBrush(Gold), cl, ct, cw2, 4);
            gfx.DrawString("Диаграмма: Приход vs Расход", F14B, new XSolidBrush(Green), cl, ct + 22);
            ct += 55;

            double mv = Math.Max((double)inc, (double)exp); if (mv == 0) mv = 1;
            double barLeft = cl + 50, barW2 = cw2 - 100, barH2 = page.Height - 140;
            double bw = barW2 / 4;

            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0xF8F8F8)), barLeft, ct, barW2, barH2);
            gfx.DrawRectangle(new XPen(Green, 0.5), barLeft, ct, barW2, barH2);

            for (int i = 0; i <= 4; i++)
            {
                double gy = ct + (barH2 / 4) * i;
                gfx.DrawLine(new XPen(XColor.FromArgb(0xDDDDDD), 0.3), barLeft, gy, barLeft + barW2, gy);
                gfx.DrawString($"{mv * (4 - i) / 4:0}", F7, new XSolidBrush(XColor.FromArgb(0x888888)), barLeft - 42, gy + 2);
            }

            double h1 = ((double)inc / mv) * barH2, h2 = ((double)exp / mv) * barH2, h3 = ((double)Math.Abs(bal) / mv) * barH2;
            gfx.DrawRectangle(new XSolidBrush(GreenIncome), barLeft + bw * 0.5 + 15, ct + barH2 - h1, bw - 30, h1);
            gfx.DrawRectangle(new XSolidBrush(RedExpense), barLeft + bw * 1.5 + 15, ct + barH2 - h2, bw - 30, h2);
            gfx.DrawRectangle(new XSolidBrush(Green), barLeft + bw * 2.5 + 15, ct + barH2 - h3, bw - 30, h3);

            double ly = ct + barH2 + 12;
            gfx.DrawString($"Приход\n{inc:0.00}", F10B, new XSolidBrush(GreenIncome), barLeft + bw * 0.5 - 15, ly);
            gfx.DrawString($"Расход\n{exp:0.00}", F10B, new XSolidBrush(RedExpense), barLeft + bw * 1.5 - 15, ly);
            gfx.DrawString($"Баланс\n{bal:0.00}", F10B, new XSolidBrush(Green), barLeft + bw * 2.5 - 15, ly);

            double lg = ct + barH2 + 60;
            gfx.DrawRectangle(new XSolidBrush(GreenIncome), cl + 30, lg, 12, 12);
            gfx.DrawString("Приход", F8, new XSolidBrush(Black), cl + 48, lg + 9);
            gfx.DrawRectangle(new XSolidBrush(RedExpense), cl + 130, lg, 12, 12);
            gfx.DrawString("Расход", F8, new XSolidBrush(Black), cl + 148, lg + 9);
            gfx.DrawRectangle(new XSolidBrush(Green), cl + 230, lg, 12, 12);
            gfx.DrawString("Баланс", F8, new XSolidBrush(Black), cl + 248, lg + 9);

            var ms = new MemoryStream(); doc.Save(ms); return ms.ToArray();
        }

        private static double DrawHdr(XGraphics g, double x, double y, string[] h, double[] cw, XColor c)
        {
            for (int i = 0; i < h.Length; i++)
            {
                double cx = x + cw.Take(i).Sum();
                g.DrawRectangle(new XSolidBrush(c), cx, y, cw[i] - 1, 18);
                g.DrawString(h[i], F8B, new XSolidBrush(Black), cx + 3, y + 12);
            }
            return y + 22;
        }

        public static byte[] ExportContractsToPdf(IEnumerable<Contract> contracts)
        {
            var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);
            double x = 25, y = 25, w = page.Width - 50;

            gfx.DrawRectangle(new XSolidBrush(Gold), x, y, w, 4);
            gfx.DrawString("Реестр договоров", F14B, new XSolidBrush(Green), x, y + 22);
            gfx.DrawString($"Дата: {DateTime.Now:dd.MM.yyyy}", F9, new XSolidBrush(XColor.FromArgb(0x888888)), x, y + 36);
            gfx.DrawLine(new XPen(Green, 1), x, y + 46, x + w, y + 46);
            y += 60;

            double[] cw = { 28, 120, 100, 100, 120 };
            y = DrawHdr(gfx, x, y, new[] { "№", "Номер", "Подписание", "Полис", "Шаблон" }, cw, Gold);

            int n = 1;
            foreach (var c in contracts)
            {
                if (y > page.Height - 30) { page = doc.AddPage(); page.Size = PdfSharpCore.PageSize.A4; gfx = XGraphics.FromPdfPage(page); y = 25; y = DrawHdr(gfx, x, y, new[] { "№", "Номер", "Подписание", "Полис", "Шаблон" }, cw, Gold); }
                if (n % 2 == 0) gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0xF2F2F2)), x, y, cw.Sum(), 16);
                gfx.DrawRectangle(new XPen(XColor.FromArgb(0xDDDDDD), 0.3), x, y, cw.Sum(), 16);
                double cx = x;
                gfx.DrawString(n.ToString(), F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[0];
                gfx.DrawString(c.ContractNumber, F8B, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[1];
                gfx.DrawString(c.SigningDate?.ToString("dd.MM.yyyy") ?? "", F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[2];
                gfx.DrawString(c.Policy?.PolicyNumber ?? "", F8, new XSolidBrush(Black), cx + 3, y + 10); cx += cw[3];
                gfx.DrawString(c.Template?.TemplateName ?? "", F8, new XSolidBrush(Black), cx + 3, y + 10);
                y += 18; n++;
            }
            y += 8;
            gfx.DrawString($"Всего: {contracts.Count()} договоров", F10B, new XSolidBrush(Green), x, y);

            var ms = new MemoryStream(); doc.Save(ms); return ms.ToArray();
        }
    }
}
