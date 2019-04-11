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
using DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class HoldingCompaniesController : ControllerBase
    {
        private readonly IAppUnitOfWork _uow;

        public HoldingCompaniesController(IAppUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/HoldingCompanies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HoldingCompanyDTO>>> GetHoldingCompanies()
        {
            return Ok(await _uow.HoldingCompanies.GetAllHoldingCompaniesAsync());
        }
        
        // GET: api/HoldingCompanies/Subsidiaries
        /*[HttpGet("{Subsidiaries}")]
        public async Task<ActionResult<IEnumerable<HoldingCompanyDTO>>> GetHoldingCompanySubsidiaries(int id)
        {
            return Ok(await _uow.HoldingCompanies.GetHoldingCompanySubsidiariesAsync(id));
        }*/


        // GET: api/HoldingCompanies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<HoldingCompanyDTO>>> GetHoldingCompany(int id)
        {
            var holdingCompany = await _uow.HoldingCompanies.GetOneHoldingCompany(id);

            if (holdingCompany == null)
            {
                return NotFound();
            }

            return Ok(holdingCompany);
        }

        // PUT: api/HoldingCompanies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHoldingCompany(int id, HoldingCompany holdingCompany)
        {
            if (id != holdingCompany.Id)
            {
                return BadRequest();
            }

            _uow.HoldingCompanies.Update(holdingCompany);
            await _uow.SaveChangesAsync();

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
    }
}
