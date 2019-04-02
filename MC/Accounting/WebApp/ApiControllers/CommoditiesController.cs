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
    public class CommoditiesController : ControllerBase
    {
        private readonly IAppUnitOfWork _uow;

        public CommoditiesController(IAppUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/Commodities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Commodity>>> GetCommodities()
        {
            return  Ok(await _uow.Commodities.AllAsync());
        }

        // GET: api/Commodities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Commodity>> GetCommodity(int id)
        {
            var commodity = await _uow.Commodities.FindAsync(id);

            if (commodity == null)
            {
                return NotFound();
            }

            return commodity;
        }

        // PUT: api/Commodities/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommodity(int id, Commodity commodity)
        {
            if (id != commodity.Id)
            {
                return BadRequest();
            }

            _uow.Commodities.Update(commodity);
            //_context.Entry(commodity).State = EntityState.Modified;
            await _uow.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Commodities
        [HttpPost]
        public async Task<ActionResult<Commodity>> PostCommodity(Commodity commodity)
        {
            await _uow.Commodities.AddAsync(commodity);
            await _uow.SaveChangesAsync();

            return CreatedAtAction("GetCommodity", new { id = commodity.Id }, commodity);
        }

        // DELETE: api/Commodities/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Commodity>> DeleteCommodity(int id)
        {
            var commodity = await _uow.Commodities.FindAsync(id);
            if (commodity == null)
            {
                return NotFound();
            }

            _uow.Commodities.Remove(commodity);
            await _uow.SaveChangesAsync();

            return commodity;
        }
    }
}
