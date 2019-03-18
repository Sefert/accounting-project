using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankInfosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BankInfosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/BankInfos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BankInfo>>> GetBankInfos()
        {
            return await _context.BankInfos.ToListAsync();
        }

        // GET: api/BankInfos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BankInfo>> GetBankInfo(int id)
        {
            var bankInfo = await _context.BankInfos.FindAsync(id);

            if (bankInfo == null)
            {
                return NotFound();
            }

            return bankInfo;
        }

        // PUT: api/BankInfos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBankInfo(int id, BankInfo bankInfo)
        {
            if (id != bankInfo.Id)
            {
                return BadRequest();
            }

            _context.Entry(bankInfo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BankInfoExists(id))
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

        // POST: api/BankInfos
        [HttpPost]
        public async Task<ActionResult<BankInfo>> PostBankInfo(BankInfo bankInfo)
        {
            _context.BankInfos.Add(bankInfo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBankInfo", new { id = bankInfo.Id }, bankInfo);
        }

        // DELETE: api/BankInfos/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<BankInfo>> DeleteBankInfo(int id)
        {
            var bankInfo = await _context.BankInfos.FindAsync(id);
            if (bankInfo == null)
            {
                return NotFound();
            }

            _context.BankInfos.Remove(bankInfo);
            await _context.SaveChangesAsync();

            return bankInfo;
        }

        private bool BankInfoExists(int id)
        {
            return _context.BankInfos.Any(e => e.Id == id);
        }
    }
}
