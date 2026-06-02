using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TEST_TRPO.Models;
using Microsoft.AspNetCore.Authorization;
using TEST_TRPO.Utilities;

namespace TEST_TRPO.Controllers
{
    [Authorize]
    public class FinancialTransactionsController : Controller
    {
        private readonly MyDbContext _context;

        public FinancialTransactionsController(MyDbContext context)
        {
            _context = context;
        }

        // GET: FinancialTransactions
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.FinancialTransactions.Include(f => f.Contract);
            return View(await myDbContext.ToListAsync());
        }

        // GET: FinancialTransactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialTransaction = await _context.FinancialTransactions
                .Include(f => f.Contract)
                .FirstOrDefaultAsync(m => m.TransactionId == id);
            if (financialTransaction == null)
            {
                return NotFound();
            }

            return View(financialTransaction);
        }

        // GET: FinancialTransactions/Create
        public IActionResult Create()
        {
            ViewData["ContractId"] = new SelectList(_context.Contracts, "ContractId", "ContractId");
            return View();
        }

        // POST: FinancialTransactions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransactionId,TransactionType,Amount,TransactionDate,ContractId")] FinancialTransaction financialTransaction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(financialTransaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ContractId"] = new SelectList(_context.Contracts, "ContractId", "ContractId", financialTransaction.ContractId);
            return View(financialTransaction);
        }

        // GET: FinancialTransactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialTransaction = await _context.FinancialTransactions.FindAsync(id);
            if (financialTransaction == null)
            {
                return NotFound();
            }
            ViewData["ContractId"] = new SelectList(_context.Contracts, "ContractId", "ContractId", financialTransaction.ContractId);
            return View(financialTransaction);
        }

        // POST: FinancialTransactions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TransactionId,TransactionType,Amount,TransactionDate,ContractId")] FinancialTransaction financialTransaction)
        {
            if (id != financialTransaction.TransactionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(financialTransaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FinancialTransactionExists(financialTransaction.TransactionId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ContractId"] = new SelectList(_context.Contracts, "ContractId", "ContractId", financialTransaction.ContractId);
            return View(financialTransaction);
        }

        // GET: FinancialTransactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialTransaction = await _context.FinancialTransactions
                .Include(f => f.Contract)
                .FirstOrDefaultAsync(m => m.TransactionId == id);
            if (financialTransaction == null)
            {
                return NotFound();
            }

            return View(financialTransaction);
        }

        // POST: FinancialTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var financialTransaction = await _context.FinancialTransactions.FindAsync(id);
            if (financialTransaction == null)
            {
                return NotFound();
            }

            var (success, errorMessage) = await DeleteHelper.TryDeleteAsync(_context, financialTransaction, "Финансовая операция");

            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Финансовая операция успешно удалена";
            return RedirectToAction(nameof(Index));
        }

        private bool FinancialTransactionExists(int id)
        {
            return _context.FinancialTransactions.Any(e => e.TransactionId == id);
        }
    }
}
