using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts.BLL.App;
using Contracts.DAL.App;
using Microsoft.AspNetCore.Mvc;
using Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace WebApp.ApiControllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]   
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class HoldingCompaniesController : ControllerBase
    {
        private readonly IAppBLL _bll;

        public HoldingCompaniesController(IAppBLL bll)
        {
            _bll = bll;
        }

        // GET: api/HoldingCompanies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PublicApi.v1.DTO.ApiHoldingCompanyDTO>>> GetHoldingCompanies()
        {
            return (await _bll.HoldingCompanies.GetAllHoldingCompaniesAsync())
                .Select(e => PublicApi.v1.Mappers.ApiHoldingCompanyMapper.MapFromBLL(e)).ToList();                
        }
        
        
        // GET: api/HoldingCompanies/Subsidiaries
        /*[HttpGet("{Subsidiaries}")]
        public async Task<ActionResult<IEnumerable<HoldingCompanyDTO>>> GetHoldingCompanySubsidiaries(int id)
        {
            return Ok(await _uow.HoldingCompanies.GetHoldingCompanySubsidiariesAsync(id));
        }*/


        // GET: api/HoldingCompanies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PublicApi.v1.DTO.ApiHoldingCompanyDTO>> GetHoldingCompany(int id)
        {
            var holdingCompany = PublicApi.v1.Mappers.ApiHoldingCompanyMapper.MapFromBLL(await _bll.HoldingCompanies.GetOneHoldingCompany(id));

            if (holdingCompany == null)
            {
                return NotFound();
            }

            return holdingCompany;
        }

        // PUT: api/HoldingCompanies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHoldingCompany(int id, PublicApi.v1.DTO.ApiHoldingCompanyDTO holdingCompany)
        {
            if (id != holdingCompany.Id)
            {
                return BadRequest();
            }

            _bll.HoldingCompanies.Update(PublicApi.v1.Mappers.ApiHoldingCompanyMapper.MapFromExternal(holdingCompany));
            await _bll.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/HoldingCompanies
        [HttpPost]
        public async Task<ActionResult<HoldingCompany>> PostHoldingCompany(DAL.App.DTO.HoldingCompanyDTO holdingCompany)
        {
            await _bll.HoldingCompanies.AddAsync(BLL.App.Mappers.BLLHoldingCompanyMapper.MapFromDAL(holdingCompany));
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetHoldingCompany", new { id = holdingCompany.Id }, holdingCompany);
        }

        // DELETE: api/HoldingCompanies/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<HoldingCompany>> DeleteHoldingCompany(int id)
        {
            var holdingCompany = await _bll.HoldingCompanies.FindAsync(id);
            if (holdingCompany == null)
            {
                return NotFound();
            }

            _bll.HoldingCompanies.Remove(holdingCompany);
            await _bll.SaveChangesAsync();

            return NoContent();
        }
    }
}
