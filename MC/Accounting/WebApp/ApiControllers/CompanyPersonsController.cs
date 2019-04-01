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
    public class CompanyPersonsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CompanyPersonsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/CompanyPersons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyPerson>>> GetCompanyPersons()
        {
            return await _context.CompanyPersons.ToListAsync();
        }

        // GET: api/CompanyPersons/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyPerson>> GetCompanyPerson(int id)
        {
            var companyPerson = await _context.CompanyPersons.FindAsync(id);

            if (companyPerson == null)
            {
                return NotFound();
            }

            return companyPerson;
        }

        // PUT: api/CompanyPersons/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCompanyPerson(int id, CompanyPerson companyPerson)
        {
            if (id != companyPerson.Id)
            {
                return BadRequest();
            }

            _context.Entry(companyPerson).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompanyPersonExists(id))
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

        // POST: api/CompanyPersons
        [HttpPost]
        public async Task<ActionResult<CompanyPerson>> PostCompanyPerson(CompanyPerson companyPerson)
        {
            _context.CompanyPersons.Add(companyPerson);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCompanyPerson", new { id = companyPerson.Id }, companyPerson);
        }

        // DELETE: api/CompanyPersons/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<CompanyPerson>> DeleteCompanyPerson(int id)
        {
            var companyPerson = await _context.CompanyPersons.FindAsync(id);
            if (companyPerson == null)
            {
                return NotFound();
            }

            _context.CompanyPersons.Remove(companyPerson);
            await _context.SaveChangesAsync();

            return companyPerson;
        }

        private bool CompanyPersonExists(int id)
        {
            return _context.CompanyPersons.Any(e => e.Id == id);
        }
    }
}
