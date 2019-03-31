using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts;
using Contracts.DAL.App;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Controllers
{
    public class HoldingCompaniesController : Controller
    {
        protected readonly IAppUnitOfWork _uow;

        public HoldingCompaniesController(IAppUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: HoldingCompanies
        public async Task<IActionResult> Index()
        {
            var appDbContext = await _uow.HoldingCompanies.AllAsync();//Include(h => h.Subsidiary);
            return View(appDbContext);
        }

        // GET: HoldingCompanies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var holdingCompany = await _uow.HoldingCompanies.FindAsync(id);
                //.Include(h => h.Subsidiary)
                //.FirstOrDefaultAsync(m => m.Id == id);
            if (holdingCompany == null)
            {
                return NotFound();
            }

            return View(holdingCompany);
        }

        // GET: HoldingCompanies/Create
        public IActionResult Create()
        {
            //ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address");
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
                await _uow.HoldingCompanies.AddAsync(holdingCompany);
                await _uow.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", holdingCompany.SubsidiaryId);
            return View(holdingCompany);
        }

        // GET: HoldingCompanies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var holdingCompany = await _uow.HoldingCompanies.FindAsync(id);
            if (holdingCompany == null)
            {
                return NotFound();
            }
            //ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", holdingCompany.SubsidiaryId);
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
            _uow.HoldingCompanies.Update(holdingCompany);
            await _uow.SaveChangesAsync();
            
            //ViewData["SubsidiaryId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", holdingCompany.SubsidiaryId);
            return View(holdingCompany);
        }

        // GET: HoldingCompanies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var holdingCompany = await _uow.HoldingCompanies.FindAsync(id);
                //.Include(h => h.Subsidiary)
                //.FirstOrDefaultAsync(m => m.Id == id);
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
            var holdingCompany = await _uow.HoldingCompanies.FindAsync(id);
            _uow.HoldingCompanies.Remove(holdingCompany);
            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
