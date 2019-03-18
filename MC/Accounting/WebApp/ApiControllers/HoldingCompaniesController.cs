using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoldingCompaniesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HoldingCompaniesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/HoldingCompanies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HoldingCompany>>> GetHoldingCompanies()
        {
            return await _context.HoldingCompanies.ToListAsync();
        }

        // GET: api/HoldingCompanies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HoldingCompany>> GetHoldingCompany(int id)
        {
            var holdingCompany = await _context.HoldingCompanies.FindAsync(id);

            if (holdingCompany == null)
            {
                return NotFound();
            }

            return holdingCompany;
        }

        // PUT: api/HoldingCompanies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHoldingCompany(int id, HoldingCompany holdingCompany)
        {
            if (id != holdingCompany.Id)
            {
                return BadRequest();
            }

            _context.Entry(holdingCompany).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HoldingCompanyExists(id))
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

        // POST: api/HoldingCompanies
        [HttpPost]
        public async Task<ActionResult<HoldingCompany>> PostHoldingCompany(HoldingCompany holdingCompany)
        {
            _context.HoldingCompanies.Add(holdingCompany);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetHoldingCompany", new { id = holdingCompany.Id }, holdingCompany);
        }

        // DELETE: api/HoldingCompanies/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<HoldingCompany>> DeleteHoldingCompany(int id)
        {
            var holdingCompany = await _context.HoldingCompanies.FindAsync(id);
            if (holdingCompany == null)
            {
                return NotFound();
            }

            _context.HoldingCompanies.Remove(holdingCompany);
            await _context.SaveChangesAsync();

            return holdingCompany;
        }

        private bool HoldingCompanyExists(int id)
        {
            return _context.HoldingCompanies.Any(e => e.Id == id);
        }
    }
}
