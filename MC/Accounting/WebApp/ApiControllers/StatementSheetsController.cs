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
    public class StatementSheetsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StatementSheetsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/StatementSheets
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatementSheet>>> GetStatementSheets()
        {
            return await _context.StatementSheets.ToListAsync();
        }

        // GET: api/StatementSheets/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StatementSheet>> GetStatementSheet(int id)
        {
            var statementSheet = await _context.StatementSheets.FindAsync(id);

            if (statementSheet == null)
            {
                return NotFound();
            }

            return statementSheet;
        }

        // PUT: api/StatementSheets/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStatementSheet(int id, StatementSheet statementSheet)
        {
            if (id != statementSheet.Id)
            {
                return BadRequest();
            }

            _context.Entry(statementSheet).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StatementSheetExists(id))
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

        // POST: api/StatementSheets
        [HttpPost]
        public async Task<ActionResult<StatementSheet>> PostStatementSheet(StatementSheet statementSheet)
        {
            _context.StatementSheets.Add(statementSheet);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStatementSheet", new { id = statementSheet.Id }, statementSheet);
        }

        // DELETE: api/StatementSheets/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<StatementSheet>> DeleteStatementSheet(int id)
        {
            var statementSheet = await _context.StatementSheets.FindAsync(id);
            if (statementSheet == null)
            {
                return NotFound();
            }

            _context.StatementSheets.Remove(statementSheet);
            await _context.SaveChangesAsync();

            return statementSheet;
        }

        private bool StatementSheetExists(int id)
        {
            return _context.StatementSheets.Any(e => e.Id == id);
        }
    }
}
