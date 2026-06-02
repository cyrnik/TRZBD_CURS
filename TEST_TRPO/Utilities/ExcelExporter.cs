using ClosedXML.Excel;
using TEST_TRPO.Models;
using System.Linq;

namespace TEST_TRPO.Utilities
{
    public static class ExcelExporter
    {
        private static readonly XLColor PrimaryGreen = XLColor.FromArgb(0x2C5F2D);
        private static readonly XLColor AccentGold = XLColor.FromArgb(0xC6A15B);
        private static readonly XLColor LightBeige = XLColor.FromArgb(0xF5F0E6);
        private static readonly XLColor White = XLColor.White;
        private static readonly XLColor GreenIncome = XLColor.FromArgb(0x2E7D32);
        private static readonly XLColor RedExpense = XLColor.FromArgb(0xC62828);

        private static void ApplyHeaderStyle(IXLCell cell)
        {
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = White;
            cell.Style.Fill.BackgroundColor = AccentGold;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(0x8B7D3C);
        }

        private static void ApplyDataStyle(IXLCell cell)
        {
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(0xE0DCD3);
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }

        public static byte[] ExportClientsToExcel(IEnumerable<Client> clients)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Клиенты");

            ws.Cell(1, 1).Value = "Клиентская база";
            ws.Cell(1, 1).Style.Font.Bold = true; ws.Cell(1, 1).Style.Font.FontSize = 18; ws.Cell(1, 1).Style.Font.FontColor = PrimaryGreen;
            ws.Cell(2, 1).Value = $"Дата: {DateTime.Now:dd.MM.yyyy}";
            ws.Cell(2, 1).Style.Font.FontSize = 10; ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(0x666666);
            ws.Row(3).Style.Fill.BackgroundColor = PrimaryGreen;

            var headers = new[] { "№", "ФИО", "Паспорт", "Телефон" };
            for (int i = 0; i < headers.Length; i++) { var c = ws.Cell(4, i + 1); c.Value = headers[i]; ApplyHeaderStyle(c); }

            int row = 5, num = 1;
            foreach (var c in clients)
            {
                ws.Cell(row, 1).Value = num++;
                ws.Cell(row, 2).Value = c.FullName;
                ws.Cell(row, 3).Value = c.Pasport;
                ws.Cell(row, 4).Value = c.Phone;
                for (int col = 1; col <= 4; col++) ApplyDataStyle(ws.Cell(row, col));
                if (num % 2 == 0) ws.Row(row).Style.Fill.BackgroundColor = LightBeige;
                row++;
            }

            row++;
            ws.Cell(row, 1).Value = $"Всего: {clients.Count()} записей";
            ws.Cell(row, 1).Style.Font.Bold = true; ws.Cell(row, 1).Style.Font.FontColor = PrimaryGreen;
            ws.Range(row, 1, row, 4).Merge();

            ws.Column(1).Width = 6; ws.Column(2).Width = 30; ws.Column(3).Width = 22; ws.Column(4).Width = 18;

            using var ms = new MemoryStream(); wb.SaveAs(ms); return ms.ToArray();
        }

        public static byte[] ExportPoliciesToExcel(IEnumerable<Policy> policies)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Полисы");

            ws.Cell(1, 1).Value = "Реестр полисов";
            ws.Cell(1, 1).Style.Font.Bold = true; ws.Cell(1, 1).Style.Font.FontSize = 18; ws.Cell(1, 1).Style.Font.FontColor = PrimaryGreen;
            ws.Cell(2, 1).Value = $"Дата: {DateTime.Now:dd.MM.yyyy}";
            ws.Cell(2, 1).Style.Font.FontSize = 10; ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(0x666666);
            ws.Row(3).Style.Fill.BackgroundColor = PrimaryGreen;

            var headers = new[] { "№", "Номер", "Заключение", "Начало", "Окончание", "Сумма", "Клиент" };
            for (int i = 0; i < headers.Length; i++) { var c = ws.Cell(4, i + 1); c.Value = headers[i]; ApplyHeaderStyle(c); }

            int row = 5, num = 1; decimal total = 0;
            foreach (var p in policies)
            {
                ws.Cell(row, 1).Value = num++;
                ws.Cell(row, 2).Value = p.PolicyNumber; ws.Cell(row, 2).Style.Font.Bold = true; ws.Cell(row, 2).Style.Font.FontColor = PrimaryGreen;
                ws.Cell(row, 3).Value = p.ConclusionDate?.ToString("dd.MM.yyyy") ?? "";
                ws.Cell(row, 4).Value = p.StartDate.ToString("dd.MM.yyyy");
                ws.Cell(row, 5).Value = p.EndDate?.ToString("dd.MM.yyyy") ?? "н.в.";
                ws.Cell(row, 6).Value = p.InsuranceSum; ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws.Cell(row, 7).Value = p.Client?.FullName ?? "";
                for (int c = 1; c <= 7; c++) ApplyDataStyle(ws.Cell(row, c));
                if (num % 2 == 0) ws.Row(row).Style.Fill.BackgroundColor = LightBeige;
                total += p.InsuranceSum; row++;
            }

            row++;
            ws.Cell(row, 5).Value = "ИТОГО:"; ws.Cell(row, 5).Style.Font.Bold = true; ws.Cell(row, 5).Style.Font.FontColor = PrimaryGreen;
            ws.Cell(row, 6).Value = total; ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00 ₽"; ws.Cell(row, 6).Style.Font.Bold = true;

            ws.Column(1).Width = 6; ws.Column(2).Width = 15; ws.Column(3).Width = 13;
            ws.Column(4).Width = 13; ws.Column(5).Width = 13; ws.Column(6).Width = 15; ws.Column(7).Width = 25;

            using var ms = new MemoryStream(); wb.SaveAs(ms); return ms.ToArray();
        }

        public static byte[] ExportContractsToExcel(IEnumerable<Contract> contracts)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Договоры");

            ws.Cell(1, 1).Value = "Реестр договоров";
            ws.Cell(1, 1).Style.Font.Bold = true; ws.Cell(1, 1).Style.Font.FontSize = 18; ws.Cell(1, 1).Style.Font.FontColor = PrimaryGreen;
            ws.Cell(2, 1).Value = $"Дата: {DateTime.Now:dd.MM.yyyy}";
            ws.Cell(2, 1).Style.Font.FontSize = 10; ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(0x666666);
            ws.Row(3).Style.Fill.BackgroundColor = PrimaryGreen;

            var headers = new[] { "№", "Номер", "Подписание", "Полис", "Шаблон" };
            for (int i = 0; i < headers.Length; i++) { var c = ws.Cell(4, i + 1); c.Value = headers[i]; ApplyHeaderStyle(c); }

            int row = 5, num = 1;
            foreach (var c in contracts)
            {
                ws.Cell(row, 1).Value = num++;
                ws.Cell(row, 2).Value = c.ContractNumber; ws.Cell(row, 2).Style.Font.Bold = true; ws.Cell(row, 2).Style.Font.FontColor = PrimaryGreen;
                ws.Cell(row, 3).Value = c.SigningDate?.ToString("dd.MM.yyyy") ?? "";
                ws.Cell(row, 4).Value = c.Policy?.PolicyNumber ?? "";
                ws.Cell(row, 5).Value = c.Template?.TemplateName ?? "";
                for (int col = 1; col <= 5; col++) ApplyDataStyle(ws.Cell(row, col));
                if (num % 2 == 0) ws.Row(row).Style.Fill.BackgroundColor = LightBeige;
                row++;
            }

            row++;
            ws.Cell(row, 1).Value = $"Всего: {contracts.Count()} договоров";
            ws.Cell(row, 1).Style.Font.Bold = true; ws.Cell(row, 1).Style.Font.FontColor = XLColor.FromArgb(0x666666);
            ws.Range(row, 1, row, 5).Merge();

            ws.Column(1).Width = 6; ws.Column(2).Width = 16; ws.Column(3).Width = 14; ws.Column(4).Width = 14; ws.Column(5).Width = 22;

            using var ms = new MemoryStream(); wb.SaveAs(ms); return ms.ToArray();
        }

        public static byte[] ExportTransactionsToExcel(IEnumerable<FinancialTransaction> transactions)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Операции");

            ws.Cell(1, 1).Value = "Финансовые отчеты";
            ws.Cell(1, 1).Style.Font.Bold = true; ws.Cell(1, 1).Style.Font.FontSize = 18; ws.Cell(1, 1).Style.Font.FontColor = PrimaryGreen;
            ws.Cell(2, 1).Value = $"Дата: {DateTime.Now:dd.MM.yyyy}";
            ws.Cell(2, 1).Style.Font.FontSize = 10; ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(0x666666);
            ws.Row(3).Style.Fill.BackgroundColor = PrimaryGreen;

            var headers = new[] { "№", "Тип", "Сумма", "Дата", "Договор" };
            for (int i = 0; i < headers.Length; i++) { var c = ws.Cell(4, i + 1); c.Value = headers[i]; ApplyHeaderStyle(c); }

            int row = 5, num = 1; decimal inc = 0, exp = 0;
            foreach (var t in transactions)
            {
                ws.Cell(row, 1).Value = num++;
                if (t.TransactionType == "Приход")
                {
                    ws.Cell(row, 2).Value = "Приход";
                    ws.Cell(row, 2).Style.Font.FontColor = GreenIncome;
                    inc += t.Amount;
                }
                else
                {
                    ws.Cell(row, 2).Value = "Расход";
                    ws.Cell(row, 2).Style.Font.FontColor = RedExpense;
                    exp += t.Amount;
                }
                ws.Cell(row, 2).Style.Font.Bold = true;
                ws.Cell(row, 3).Value = t.Amount; ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws.Cell(row, 4).Value = t.TransactionDate.ToString("dd.MM.yyyy");
                ws.Cell(row, 5).Value = t.Contract?.ContractNumber ?? "";
                for (int c = 1; c <= 5; c++) ApplyDataStyle(ws.Cell(row, c));
                if (num % 2 == 0) ws.Row(row).Style.Fill.BackgroundColor = LightBeige;
                row++;
            }

            row++;
            ws.Cell(row, 3).Value = "ПРИХОД:"; ws.Cell(row, 3).Style.Font.Bold = true; ws.Cell(row, 3).Style.Font.FontColor = GreenIncome;
            ws.Cell(row, 4).Value = inc; ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00 ₽";
            row++;
            ws.Cell(row, 3).Value = "РАСХОД:"; ws.Cell(row, 3).Style.Font.Bold = true; ws.Cell(row, 3).Style.Font.FontColor = RedExpense;
            ws.Cell(row, 4).Value = exp; ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00 ₽";
            row++;
            var bal = inc - exp;
            ws.Cell(row, 3).Value = "БАЛАНС:"; ws.Cell(row, 3).Style.Font.Bold = true; ws.Cell(row, 3).Style.Font.FontColor = PrimaryGreen;
            ws.Cell(row, 4).Value = bal; ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00 ₽";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 4).Style.Fill.BackgroundColor = XLColor.FromArgb(0xE8F5E9);

            ws.Column(1).Width = 6; ws.Column(2).Width = 12; ws.Column(3).Width = 15; ws.Column(4).Width = 13; ws.Column(5).Width = 15;

            using var ms = new MemoryStream(); wb.SaveAs(ms); return ms.ToArray();
        }

        public static byte[] ExportUsersToExcel(IEnumerable<User> users)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Пользователи");

            ws.Cell(1, 1).Value = "Учетные записи";
            ws.Cell(1, 1).Style.Font.Bold = true; ws.Cell(1, 1).Style.Font.FontSize = 18; ws.Cell(1, 1).Style.Font.FontColor = PrimaryGreen;
            ws.Cell(2, 1).Value = $"Дата: {DateTime.Now:dd.MM.yyyy}";
            ws.Cell(2, 1).Style.Font.FontSize = 10; ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(0x666666);
            ws.Row(3).Style.Fill.BackgroundColor = PrimaryGreen;

            var headers = new[] { "№", "Логин", "ФИО", "Должность", "Email", "Роль" };
            for (int i = 0; i < headers.Length; i++) { var c = ws.Cell(4, i + 1); c.Value = headers[i]; ApplyHeaderStyle(c); }

            int row = 5, num = 1;
            foreach (var u in users)
            {
                ws.Cell(row, 1).Value = num++;
                ws.Cell(row, 2).Value = u.Login; ws.Cell(row, 2).Style.Font.Bold = true; ws.Cell(row, 2).Style.Font.FontColor = PrimaryGreen;
                ws.Cell(row, 3).Value = u.FullName;
                ws.Cell(row, 4).Value = u.Position ?? "";
                ws.Cell(row, 5).Value = u.Email ?? "";
                ws.Cell(row, 6).Value = u.Role?.RoleName ?? "";
                ws.Cell(row, 6).Style.Font.Bold = true;
                ws.Cell(row, 6).Style.Fill.BackgroundColor = XLColor.FromArgb(0xE8F5E9);
                ws.Cell(row, 6).Style.Font.FontColor = GreenIncome;
                for (int c = 1; c <= 6; c++) ApplyDataStyle(ws.Cell(row, c));
                if (num % 2 == 0) ws.Row(row).Style.Fill.BackgroundColor = LightBeige;
                row++;
            }

            row++;
            ws.Cell(row, 1).Value = $"Всего: {users.Count()} пользователей";
            ws.Cell(row, 1).Style.Font.Bold = true; ws.Cell(row, 1).Style.Font.FontColor = XLColor.FromArgb(0x666666);
            ws.Range(row, 1, row, 6).Merge();

            ws.Column(1).Width = 6; ws.Column(2).Width = 16; ws.Column(3).Width = 28;
            ws.Column(4).Width = 18; ws.Column(5).Width = 22; ws.Column(6).Width = 16;

            using var ms = new MemoryStream(); wb.SaveAs(ms); return ms.ToArray();
        }
    }
}
