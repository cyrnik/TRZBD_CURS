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
    public class InsuranceEventsController : Controller
    {
        private readonly MyDbContext _context;

        public InsuranceEventsController(MyDbContext context)
        {
            _context = context;
        }

        // GET: InsuranceEvents
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.InsuranceEvents.Include(i => i.Policy);
            return View(await myDbContext.ToListAsync());
        }

        // GET: InsuranceEvents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var insuranceEvent = await _context.InsuranceEvents
                .Include(i => i.Policy)
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (insuranceEvent == null)
            {
                return NotFound();
            }

            return View(insuranceEvent);
        }

        // GET: InsuranceEvents/Create
        public IActionResult Create()
        {
            ViewData["PolicyId"] = new SelectList(_context.Policies, "PolicyId", "PolicyId");
            return View();
        }

        // POST: InsuranceEvents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventId,PolicyId,EventDate,Description")] InsuranceEvent insuranceEvent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(insuranceEvent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PolicyId"] = new SelectList(_context.Policies, "PolicyId", "PolicyId", insuranceEvent.PolicyId);
            return View(insuranceEvent);
        }

        // GET: InsuranceEvents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var insuranceEvent = await _context.InsuranceEvents.FindAsync(id);
            if (insuranceEvent == null)
            {
                return NotFound();
            }
            ViewData["PolicyId"] = new SelectList(_context.Policies, "PolicyId", "PolicyId", insuranceEvent.PolicyId);
            return View(insuranceEvent);
        }

        // POST: InsuranceEvents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,PolicyId,EventDate,Description")] InsuranceEvent insuranceEvent)
        {
            if (id != insuranceEvent.EventId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(insuranceEvent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InsuranceEventExists(insuranceEvent.EventId))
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
            ViewData["PolicyId"] = new SelectList(_context.Policies, "PolicyId", "PolicyId", insuranceEvent.PolicyId);
            return View(insuranceEvent);
        }

        // GET: InsuranceEvents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var insuranceEvent = await _context.InsuranceEvents
                .Include(i => i.Policy)
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (insuranceEvent == null)
            {
                return NotFound();
            }

            return View(insuranceEvent);
        }

        // POST: InsuranceEvents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var insuranceEvent = await _context.InsuranceEvents.FindAsync(id);
            if (insuranceEvent == null)
            {
                return NotFound();
            }

            var (success, errorMessage) = await DeleteHelper.TryDeleteAsync(_context, insuranceEvent, "Страховой случай");

            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Страховой случай успешно удалён";
            return RedirectToAction(nameof(Index));
        }

        private bool InsuranceEventExists(int id)
        {
            return _context.InsuranceEvents.Any(e => e.EventId == id);
        }
    }
}
