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
    public class StatementSheetsController : ControllerBase
    {
        private readonly IAppUnitOfWork _uow;

        public StatementSheetsController(IAppUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/StatementSheets
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatementSheet>>> GetStatementSheets()
        {
            return Ok(await _uow.StatementSheets.AllAsync());
        }

        // GET: api/StatementSheets/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StatementSheet>> GetStatementSheet(int id)
        {
            var statementSheet = await _uow.StatementSheets.FindAsync(id);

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

            _uow.StatementSheets.Update(statementSheet);
            await _uow.SaveChangesAsync();
            
            return NoContent();
        }

        // POST: api/StatementSheets
        [HttpPost]
        public async Task<ActionResult<StatementSheet>> PostStatementSheet(StatementSheet statementSheet)
        {
            await _uow.StatementSheets.AddAsync(statementSheet);
            await _uow.SaveChangesAsync();

            return CreatedAtAction("GetStatementSheet", new { id = statementSheet.Id }, statementSheet);
        }

        // DELETE: api/StatementSheets/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<StatementSheet>> DeleteStatementSheet(int id)
        {
            var statementSheet = await _uow.StatementSheets.FindAsync(id);
            if (statementSheet == null)
            {
                return NotFound();
            }

            _uow.StatementSheets.Remove(statementSheet);
            await _uow.SaveChangesAsync();

            return statementSheet;
        }
    }
}
