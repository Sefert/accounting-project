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
    public class PersonsInvoicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PersonsInvoicesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/PersonsInvoices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonsInvoice>>> GetPersonsInvoices()
        {
            return await _context.PersonsInvoices.ToListAsync();
        }

        // GET: api/PersonsInvoices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PersonsInvoice>> GetPersonsInvoice(int id)
        {
            var personsInvoice = await _context.PersonsInvoices.FindAsync(id);

            if (personsInvoice == null)
            {
                return NotFound();
            }

            return personsInvoice;
        }

        // PUT: api/PersonsInvoices/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPersonsInvoice(int id, PersonsInvoice personsInvoice)
        {
            if (id != personsInvoice.Id)
            {
                return BadRequest();
            }

            _context.Entry(personsInvoice).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonsInvoiceExists(id))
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

        // POST: api/PersonsInvoices
        [HttpPost]
        public async Task<ActionResult<PersonsInvoice>> PostPersonsInvoice(PersonsInvoice personsInvoice)
        {
            _context.PersonsInvoices.Add(personsInvoice);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPersonsInvoice", new { id = personsInvoice.Id }, personsInvoice);
        }

        // DELETE: api/PersonsInvoices/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<PersonsInvoice>> DeletePersonsInvoice(int id)
        {
            var personsInvoice = await _context.PersonsInvoices.FindAsync(id);
            if (personsInvoice == null)
            {
                return NotFound();
            }

            _context.PersonsInvoices.Remove(personsInvoice);
            await _context.SaveChangesAsync();

            return personsInvoice;
        }

        private bool PersonsInvoiceExists(int id)
        {
            return _context.PersonsInvoices.Any(e => e.Id == id);
        }
    }
}
