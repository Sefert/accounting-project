using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Controllers
{
    public class BankInfosController : Controller
    {
        //private readonly AppDbContext _context;
        private readonly IBankRepository _bankRepository;

        public BankInfosController(IBankRepository bankRepository)
        {
            _bankRepository = bankRepository;
            //_context = context;
        }

        // GET: BankInfos
        public async Task<IActionResult> Index()
        {
            //var appDbContext = _bankRepository.BankInfos.Include(b => b.HoldingCompany));
            return View(await _bankRepository.AllAsync());
        }

        // GET: BankInfos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bankInfo = await _bankRepository.FindAsync(id);
            if (bankInfo == null)
            {
                return NotFound();
            }

            return View(bankInfo);
        }

        // GET: BankInfos/Create
        public IActionResult Create()
        {
            //ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address");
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
                await _bankRepository.AddAsync(bankInfo);
                await _bankRepository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", bankInfo.HoldingCompanyId);
            return View(bankInfo);
        }

        // GET: BankInfos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bankInfo = await _bankRepository.FindAsync(id);
            if (bankInfo == null)
            {
                return NotFound();
            }
            //ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", bankInfo.HoldingCompanyId);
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
                _bankRepository.Update(bankInfo);
                await _bankRepository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //ViewData["HoldingCompanyId"] = new SelectList(_context.HoldingCompanies, "Id", "Address", bankInfo.HoldingCompanyId);
            return View(bankInfo);
        }

        // GET: BankInfos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bankInfo = await _bankRepository.FindAsync(id);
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
            _bankRepository.Remove(id);
            await _bankRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
