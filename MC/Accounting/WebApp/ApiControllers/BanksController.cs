using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts.BLL.App;
using Contracts.DAL.App;
using Microsoft.AspNetCore.Mvc;
using Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace WebApp.ApiControllers
{
    [Route("api/HoldingCompanies/[controller]")]
    [ApiController]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class BanksController : ControllerBase
    {
        private readonly IAppBLL _bll;

        public BanksController(IAppBLL bll)
        {
            _bll = bll;
        }
      
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<PublicApi.v1.DTO.ApiBankDTO>>> GetHoldingCompanyBanks(int id)
        {
            return (await _bll.Banks.GetCompanyBanksAsync(id))
                .Select(e => PublicApi.v1.Mappers.ApiBankMapper.MapFromBLL(e)).ToList(); 
        }
        /*// GET: api/Banks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BankDTO>>> GetBanks()
        {
            //TODO: repair allasync
            return Ok(await _uow.Banks.AllAsync());
        }

        // GET: api/Banks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Bank>> GetBank(int id)
        {
            var bank = await _uow.Banks.FindAsync(id);

            if (bank == null)
            {
                return NotFound();
            }

            return bank;
        }

        // PUT: api/Banks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBank(int id, Bank bank)
        {
            if (id != bank.Id)
            {
                return BadRequest();
            }

            //_context.Entry(bank).State = EntityState.Modified;
            _uow.Banks.Update(bank);
            await _uow.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Banks
        [HttpPost]
        public async Task<ActionResult<Bank>> PostBank(Bank bank)
        {
            await _uow.Banks.AddAsync(bank);
            await _uow.SaveChangesAsync();

            return CreatedAtAction("GetBank", new { id = bank.Id }, bank);
        }

        // DELETE: api/Banks/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Bank>> DeleteBank(int id)
        {
            var bank = await _uow.Banks.FindAsync(id);
            if (bank == null)
            {
                return NotFound();
            }

            _uow.Banks.Remove(bank);
            await _uow.SaveChangesAsync();

            return bank;
        }*/
    }
}
