using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts.DAL.App;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAL;
using DAL.App.EF;
using Domain;
using Microsoft.AspNetCore.Authorization;

namespace WebApp.ApiControllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FiscalYearsController : ControllerBase
    {
        private readonly IAppUnitOfWork _uow;

        public FiscalYearsController(IAppUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/FiscalYears
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FiscalYear>>> GetFiscalYears()
        {
            return Ok(await _uow.FiscalYears.AllAsync());
        }

        // GET: api/FiscalYears/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FiscalYear>> GetFiscalYear(int id)
        {
            var fiscalYear = await _uow.FiscalYears.FindAsync(id);

            if (fiscalYear == null)
            {
                return NotFound();
            }

            return fiscalYear;
        }

        // PUT: api/FiscalYears/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFiscalYear(int id, FiscalYear fiscalYear)
        {
            if (id != fiscalYear.Id)
            {
                return BadRequest();
            }

            _uow.FiscalYears.Update(fiscalYear);
            await _uow.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/FiscalYears
        [HttpPost]
        public async Task<ActionResult<FiscalYear>> PostFiscalYear(FiscalYear fiscalYear)
        {
            await _uow.FiscalYears.AddAsync(fiscalYear);
            await _uow.SaveChangesAsync();

            return CreatedAtAction("GetFiscalYear", new { id = fiscalYear.Id }, fiscalYear);
        }

        // DELETE: api/FiscalYears/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<FiscalYear>> DeleteFiscalYear(int id)
        {
            var fiscalYear = await _uow.FiscalYears.FindAsync(id);
            if (fiscalYear == null)
            {
                return NotFound();
            }

            _uow.FiscalYears.Remove(fiscalYear);
            await _uow.SaveChangesAsync();

            return fiscalYear;
        }
    }
}
