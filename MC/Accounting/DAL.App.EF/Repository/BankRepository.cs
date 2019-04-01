using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class BankRepository : BaseRepositoryAsync<Bank>, IBankRepository
    {
        public BankRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public async Task<IEnumerable<BankDTO>> GetAllBanksAsync()
        {
            return await RepositoryDbSet
                    //take a list of objects iterate over it and return list of smt else
                .Select(b => new BankDTO(b.Id, b.Name, b.Account, b.Iban, b.SwiftBic))
                .ToListAsync();
        }
    }
}