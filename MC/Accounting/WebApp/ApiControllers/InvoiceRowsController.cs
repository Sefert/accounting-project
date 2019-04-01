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
    public class InvoiceRowsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoiceRowsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/InvoiceRows
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceRow>>> GetInvoiceRows()
        {
            return await _context.InvoiceRows.ToListAsync();
        }

        // GET: api/InvoiceRows/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceRow>> GetInvoiceRow(int id)
        {
            var invoiceRow = await _context.InvoiceRows.FindAsync(id);

            if (invoiceRow == null)
            {
                return NotFound();
            }

            return invoiceRow;
        }

        // PUT: api/InvoiceRows/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInvoiceRow(int id, InvoiceRow invoiceRow)
        {
            if (id != invoiceRow.Id)
            {
                return BadRequest();
            }

            _context.Entry(invoiceRow).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InvoiceRowExists(id))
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

        // POST: api/InvoiceRows
        [HttpPost]
        public async Task<ActionResult<InvoiceRow>> PostInvoiceRow(InvoiceRow invoiceRow)
        {
            _context.InvoiceRows.Add(invoiceRow);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInvoiceRow", new { id = invoiceRow.Id }, invoiceRow);
        }

        // DELETE: api/InvoiceRows/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<InvoiceRow>> DeleteInvoiceRow(int id)
        {
            var invoiceRow = await _context.InvoiceRows.FindAsync(id);
            if (invoiceRow == null)
            {
                return NotFound();
            }

            _context.InvoiceRows.Remove(invoiceRow);
            await _context.SaveChangesAsync();

            return invoiceRow;
        }

        private bool InvoiceRowExists(int id)
        {
            return _context.InvoiceRows.Any(e => e.Id == id);
        }
    }
}
