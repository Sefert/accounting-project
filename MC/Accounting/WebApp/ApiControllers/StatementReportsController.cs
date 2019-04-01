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
    public class StatementReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StatementReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/StatementReports
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatementReport>>> GetStatementReports()
        {
            return await _context.StatementReports.ToListAsync();
        }

        // GET: api/StatementReports/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StatementReport>> GetStatementReport(int id)
        {
            var statementReport = await _context.StatementReports.FindAsync(id);

            if (statementReport == null)
            {
                return NotFound();
            }

            return statementReport;
        }

        // PUT: api/StatementReports/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStatementReport(int id, StatementReport statementReport)
        {
            if (id != statementReport.Id)
            {
                return BadRequest();
            }

            _context.Entry(statementReport).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StatementReportExists(id))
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

        // POST: api/StatementReports
        [HttpPost]
        public async Task<ActionResult<StatementReport>> PostStatementReport(StatementReport statementReport)
        {
            _context.StatementReports.Add(statementReport);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStatementReport", new { id = statementReport.Id }, statementReport);
        }

        // DELETE: api/StatementReports/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<StatementReport>> DeleteStatementReport(int id)
        {
            var statementReport = await _context.StatementReports.FindAsync(id);
            if (statementReport == null)
            {
                return NotFound();
            }

            _context.StatementReports.Remove(statementReport);
            await _context.SaveChangesAsync();

            return statementReport;
        }

        private bool StatementReportExists(int id)
        {
            return _context.StatementReports.Any(e => e.Id == id);
        }
    }
}
