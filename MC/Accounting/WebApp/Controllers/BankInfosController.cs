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
    public class BankInfosController : Controller
    {
        private readonly AppDbContext _context;

        public BankInfosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: BankInfos
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.BankInfos.Include(b => b.HoldingCompany);
            return View(await appDbContext.ToListAsync());
        }

        // GET: BankInfos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bankInfo = await _context.BankInfos
                .Include(b => b.HoldingCompany)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bankInfo == null)
            {
                return NotFound();
            }

            return View(bankInfo);
        }

        // GET: BankInfos/Create
        public IActionResult Create()
        {
            ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address");
            return View();
        }

        // POST: BankInfos/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Account,Iban,SwiftBic,HoldingCompanyId,Id")] BankInfo bankInfo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bankInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", bankInfo.HoldingCompanyId);
            return View(bankInfo);
        }

        // GET: BankInfos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bankInfo = await _context.BankInfos.FindAsync(id);
            if (bankInfo == null)
            {
                return NotFound();
            }
            ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", bankInfo.HoldingCompanyId);
            return View(bankInfo);
        }

        // POST: BankInfos/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,Account,Iban,SwiftBic,HoldingCompanyId,Id")] BankInfo bankInfo)
        {
            if (id != bankInfo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bankInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BankInfoExists(bankInfo.Id))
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
            ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", bankInfo.HoldingCompanyId);
            return View(bankInfo);
        }

        // GET: BankInfos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bankInfo = await _context.BankInfos
                .Include(b => b.HoldingCompany)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bankInfo == null)
            {
                return NotFound();
            }

            return View(bankInfo);
        }

        // POST: BankInfos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bankInfo = await _context.BankInfos.FindAsync(id);
            _context.BankInfos.Remove(bankInfo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BankInfoExists(int id)
        {
            return _context.BankInfos.Any(e => e.Id == id);
        }
    }
}
