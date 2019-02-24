using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Controllers
{
    public class HoldingCompaniesController : Controller
    {
        private readonly AppDbContext _context;

        public HoldingCompaniesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: HoldingCompanies
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.HoldingCompanies.Include(h => h.Subsidiary);
            return View(await appDbContext.ToListAsync());
        }

        // GET: HoldingCompanies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var holdingCompany = await _context.HoldingCompanies
                .Include(h => h.Subsidiary)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (holdingCompany == null)
            {
                return NotFound();
            }

            return View(holdingCompany);
        }

        // GET: HoldingCompanies/Create
        public IActionResult Create()
        {
            ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address");
            return View();
        }

        // POST: HoldingCompanies/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RegistrationNumber,VatRegistration,SubsidiaryId,Name,Address,Id")] HoldingCompany holdingCompany)
        {
            if (ModelState.IsValid)
            {
                _context.Add(holdingCompany);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", holdingCompany.SubsidiaryId);
            return View(holdingCompany);
        }

        // GET: HoldingCompanies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var holdingCompany = await _context.HoldingCompanies.FindAsync(id);
            if (holdingCompany == null)
            {
                return NotFound();
            }
            ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", holdingCompany.SubsidiaryId);
            return View(holdingCompany);
        }

        // POST: HoldingCompanies/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RegistrationNumber,VatRegistration,SubsidiaryId,Name,Address,Id")] HoldingCompany holdingCompany)
        {
            if (id != holdingCompany.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(holdingCompany);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HoldingCompanyExists(holdingCompany.Id))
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
            ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", holdingCompany.SubsidiaryId);
            return View(holdingCompany);
        }

        // GET: HoldingCompanies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var holdingCompany = await _context.HoldingCompanies
                .Include(h => h.Subsidiary)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (holdingCompany == null)
            {
                return NotFound();
            }

            return View(holdingCompany);
        }

        // POST: HoldingCompanies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var holdingCompany = await _context.HoldingCompanies.FindAsync(id);
            _context.HoldingCompanies.Remove(holdingCompany);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HoldingCompanyExists(int id)
        {
            return _context.HoldingCompanies.Any(e => e.Id == id);
        }
    }
}
