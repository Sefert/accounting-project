using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts.DAL.App;
using Contracts.DAL.App.Repositories;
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
        private readonly IAppUnitOfWork _uow;

        public HoldingCompaniesController(IAppUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/HoldingCompanies
        [HttpGet]
        public async Task<IEnumerable<HoldingCompany>> GetHoldingCompanies()
        {
            return await _uow.HoldingCompanies.AllAsync();
        }

        // GET: api/HoldingCompanies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HoldingCompany>> GetHoldingCompany(int id)
        {
            var holdingCompany = await _uow.HoldingCompanies.FindAsync(id);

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

            //_context.Entry(holdingCompany).State = EntityState.Modified;
            _uow.HoldingCompanies.Update(holdingCompany);

            try
            {
                await _uow.SaveChangesAsync();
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
            await _uow.HoldingCompanies.AddAsync(holdingCompany);
            await _uow.SaveChangesAsync();

            return CreatedAtAction("GetHoldingCompany", new { id = holdingCompany.Id }, holdingCompany);
        }

        // DELETE: api/HoldingCompanies/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<HoldingCompany>> DeleteHoldingCompany(int id)
        {
            var holdingCompany = await _uow.HoldingCompanies.FindAsync(id);
            if (holdingCompany == null)
            {
                return NotFound();
            }

            _uow.HoldingCompanies.Remove(holdingCompany);
            await _uow.SaveChangesAsync();

            return holdingCompany;
        }

        private bool HoldingCompanyExists(int id)
        {
            return _uow.HoldingCompanies.Equals(id);
        }
    }
}
