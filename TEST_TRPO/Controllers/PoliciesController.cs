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
    public class PoliciesController : Controller
    {
        private readonly MyDbContext _context;

        public PoliciesController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Policies
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.Policies.Include(p => p.Client).Include(p => p.PolicyType).Include(p => p.User);
            return View(await myDbContext.ToListAsync());
        }

        // GET: Policies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var policy = await _context.Policies
                .Include(p => p.Client)
                .Include(p => p.PolicyType)
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.PolicyId == id);
            if (policy == null)
            {
                return NotFound();
            }

            return View(policy);
        }

        // GET: Policies/Create
        public IActionResult Create()
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "ClientId");
            ViewData["PolicyTypeId"] = new SelectList(_context.PolicyTypes, "PolicyTypeId", "PolicyTypeId");
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }

        // POST: Policies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PolicyId,PolicyNumber,ConclusionDate,StartDate,EndDate,InsuranceSum,PolicyTypeId,UserId,ClientId")] Policy policy)
        {
            if (ModelState.IsValid)
            {
                _context.Add(policy);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "ClientId", policy.ClientId);
            ViewData["PolicyTypeId"] = new SelectList(_context.PolicyTypes, "PolicyTypeId", "PolicyTypeId", policy.PolicyTypeId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", policy.UserId);
            return View(policy);
        }

        // GET: Policies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var policy = await _context.Policies.FindAsync(id);
            if (policy == null)
            {
                return NotFound();
            }
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "ClientId", policy.ClientId);
            ViewData["PolicyTypeId"] = new SelectList(_context.PolicyTypes, "PolicyTypeId", "PolicyTypeId", policy.PolicyTypeId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", policy.UserId);
            return View(policy);
        }

        // POST: Policies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PolicyId,PolicyNumber,ConclusionDate,StartDate,EndDate,InsuranceSum,PolicyTypeId,UserId,ClientId")] Policy policy)
        {
            if (id != policy.PolicyId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(policy);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PolicyExists(policy.PolicyId))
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
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "ClientId", policy.ClientId);
            ViewData["PolicyTypeId"] = new SelectList(_context.PolicyTypes, "PolicyTypeId", "PolicyTypeId", policy.PolicyTypeId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", policy.UserId);
            return View(policy);
        }

        // GET: Policies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var policy = await _context.Policies
                .Include(p => p.Client)
                .Include(p => p.PolicyType)
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.PolicyId == id);
            if (policy == null)
            {
                return NotFound();
            }

            return View(policy);
        }

        // POST: Policies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy == null)
            {
                return NotFound();
            }

            var (success, errorMessage) = await DeleteHelper.TryDeleteAsync(_context, policy, "Полис");

            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Полис успешно удалён";
            return RedirectToAction(nameof(Index));
        }

        private bool PolicyExists(int id)
        {
            return _context.Policies.Any(e => e.PolicyId == id);
        }
    }
}
