using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TEST_TRPO.Models;
using TEST_TRPO.Utilities;
using System.Globalization;

namespace TEST_TRPO.Controllers
{
    public class ExportController : Controller
    {
        private readonly MyDbContext _context;

        public ExportController(MyDbContext context)
        {
            _context = context;
        }

        // Страница выбора периода
        public IActionResult Index()
        {
            ViewBag.PeriodTitle = "Выбор периода для экспорта";
            return View();
        }

        // Страница с формой выбора параметров
        public IActionResult PdfOptions(string type)
        {
            ViewBag.ExportType = type;
            
            switch (type)
            {
                case "policies":
                    ViewBag.Title = "Экспорт полисов в PDF";
                    ViewBag.Clients = new SelectList(_context.Clients.ToList(), "ClientId", "FullName");
                    return View();
                case "transactions":
                    ViewBag.Title = "Экспорт финансов в PDF";
                    return View();
                case "contracts":
                    ViewBag.Title = "Экспорт договоров в PDF";
                    return View();
                case "clients":
                    // Для клиентов период не нужен — сразу экспортируем
                    var clients = _context.Clients.ToList();
                    var fileBytes = PdfExporter.ExportClientsToPdf(clients);
                    return File(fileBytes, "application/pdf", "Клиенты.pdf");
                default:
                    return NotFound();
            }
        }

        // Генерация PDF с выбранным периодом
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GeneratePdf(string type, string dateFrom, string dateTo, int? clientId = null)
        {
            DateTime? from = null;
            DateTime? to = null;

            if (!string.IsNullOrEmpty(dateFrom) && DateOnly.TryParse(dateFrom, CultureInfo.InvariantCulture, out var dFrom))
                from = dFrom.ToDateTime(TimeOnly.MinValue);

            if (!string.IsNullOrEmpty(dateTo) && DateOnly.TryParse(dateTo, CultureInfo.InvariantCulture, out var dTo))
                to = dTo.ToDateTime(TimeOnly.MaxValue);

            byte[] fileBytes;
            string fileName;

            switch (type)
            {
                case "policies":
                    {
                        var query = _context.Policies.Include(p => p.Client).AsQueryable();
                        if (from.HasValue) query = query.Where(p => p.StartDate >= DateOnly.FromDateTime(from.Value));
                        if (to.HasValue) query = query.Where(p => p.StartDate <= DateOnly.FromDateTime(to.Value));
                        if (clientId.HasValue) query = query.Where(p => p.ClientId == clientId.Value);
                        var data = await query.ToListAsync();
                        fileBytes = PdfExporter.ExportPoliciesToPdf(data);
                        fileName = $"Полисы_{dateFrom ?? "все"}_{dateTo ?? "все"}.pdf";
                    }
                    break;

                case "transactions":
                    {
                        var query = _context.FinancialTransactions.Include(t => t.Contract).AsQueryable();
                        if (from.HasValue) query = query.Where(t => t.TransactionDate >= DateOnly.FromDateTime(from.Value));
                        if (to.HasValue) query = query.Where(t => t.TransactionDate <= DateOnly.FromDateTime(to.Value));
                        var data = await query.ToListAsync();
                        fileBytes = PdfExporter.ExportTransactionsToPdf(data);
                        fileName = $"Финансы_{dateFrom ?? "все"}_{dateTo ?? "все"}.pdf";
                    }
                    break;

                case "contracts":
                    {
                        var query = _context.Contracts.Include(c => c.Policy).Include(c => c.Template).AsQueryable();
                        if (from.HasValue) query = query.Where(c => c.SigningDate >= DateOnly.FromDateTime(from.Value));
                        if (to.HasValue) query = query.Where(c => c.SigningDate <= DateOnly.FromDateTime(to.Value));
                        var data = await query.ToListAsync();
                        fileBytes = PdfExporter.ExportContractsToPdf(data);
                        fileName = $"Договоры_{dateFrom ?? "все"}_{dateTo ?? "все"}.pdf";
                    }
                    break;

                default:
                    return NotFound();
            }

            return File(fileBytes, "application/pdf", fileName);
        }

        // Excel экспорт (без периода — все данные)
        public async Task<IActionResult> ClientsExcel()
        {
            var data = await _context.Clients.ToListAsync();
            var fileBytes = ExcelExporter.ExportClientsToExcel(data);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Клиенты.xlsx");
        }

        public async Task<IActionResult> PoliciesExcel()
        {
            var data = await _context.Policies.Include(p => p.Client).ToListAsync();
            var fileBytes = ExcelExporter.ExportPoliciesToExcel(data);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Полисы.xlsx");
        }

        public async Task<IActionResult> ContractsExcel()
        {
            var data = await _context.Contracts.Include(c => c.Policy).Include(c => c.Template).ToListAsync();
            var fileBytes = ExcelExporter.ExportContractsToExcel(data);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Договоры.xlsx");
        }

        public async Task<IActionResult> TransactionsExcel()
        {
            var data = await _context.FinancialTransactions.Include(t => t.Contract).ToListAsync();
            var fileBytes = ExcelExporter.ExportTransactionsToExcel(data);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Финансовые_операции.xlsx");
        }

        public async Task<IActionResult> UsersExcel()
        {
            var data = await _context.Users.Include(u => u.Role).ToListAsync();
            var fileBytes = ExcelExporter.ExportUsersToExcel(data);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Пользователи.xlsx");
        }

        public async Task<IActionResult> ClientsPdf()
        {
            var data = await _context.Clients.ToListAsync();
            var fileBytes = PdfExporter.ExportClientsToPdf(data);
            return File(fileBytes, "application/pdf", "Клиенты.pdf");
        }
    }
}
