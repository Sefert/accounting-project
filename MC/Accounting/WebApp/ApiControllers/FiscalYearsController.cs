using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAL;
using DAL.App.EF;
using Domain;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FiscalYearsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FiscalYearsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/FiscalYears
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FiscalYear>>> GetFiscalYears()
        {
            return await _context.FiscalYears.ToListAsync();
        }

        // GET: api/FiscalYears/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FiscalYear>> GetFiscalYear(int id)
        {
            var fiscalYear = await _context.FiscalYears.FindAsync(id);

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

            _context.Entry(fiscalYear).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FiscalYearExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/FiscalYears
        [HttpPost]
        public async Task<ActionResult<FiscalYear>> PostFiscalYear(FiscalYear fiscalYear)
        {
            _context.FiscalYears.Add(fiscalYear);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFiscalYear", new { id = fiscalYear.Id }, fiscalYear);
        }

        // DELETE: api/FiscalYears/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<FiscalYear>> DeleteFiscalYear(int id)
        {
            var fiscalYear = await _context.FiscalYears.FindAsync(id);
            if (fiscalYear == null)
            {
                return NotFound();
            }

            _context.FiscalYears.Remove(fiscalYear);
            await _context.SaveChangesAsync();

            return fiscalYear;
        }

        private bool FiscalYearExists(int id)
        {
            return _context.FiscalYears.Any(e => e.Id == id);
        }
    }
}
