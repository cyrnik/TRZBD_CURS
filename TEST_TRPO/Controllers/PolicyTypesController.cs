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
    public class PolicyTypesController : Controller
    {
        private readonly MyDbContext _context;

        public PolicyTypesController(MyDbContext context)
        {
            _context = context;
        }

        // GET: PolicyTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.PolicyTypes.ToListAsync());
        }

        // GET: PolicyTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var policyType = await _context.PolicyTypes
                .FirstOrDefaultAsync(m => m.PolicyTypeId == id);
            if (policyType == null)
            {
                return NotFound();
            }

            return View(policyType);
        }

        // GET: PolicyTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PolicyTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PolicyTypeId,TypeName,Category,BaseRate")] PolicyType policyType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(policyType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(policyType);
        }

        // GET: PolicyTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var policyType = await _context.PolicyTypes.FindAsync(id);
            if (policyType == null)
            {
                return NotFound();
            }
            return View(policyType);
        }

        // POST: PolicyTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PolicyTypeId,TypeName,Category,BaseRate")] PolicyType policyType)
        {
            if (id != policyType.PolicyTypeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(policyType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PolicyTypeExists(policyType.PolicyTypeId))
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
            return View(policyType);
        }

        // GET: PolicyTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var policyType = await _context.PolicyTypes
                .FirstOrDefaultAsync(m => m.PolicyTypeId == id);
            if (policyType == null)
            {
                return NotFound();
            }

            return View(policyType);
        }

        // POST: PolicyTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var policyType = await _context.PolicyTypes.FindAsync(id);
            if (policyType == null)
            {
                return NotFound();
            }

            var (success, errorMessage) = await DeleteHelper.TryDeleteAsync(_context, policyType, "Тип полиса");

            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Тип полиса успешно удалён";
            return RedirectToAction(nameof(Index));
        }

        private bool PolicyTypeExists(int id)
        {
            return _context.PolicyTypes.Any(e => e.PolicyTypeId == id);
        }
    }
}
