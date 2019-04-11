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
    public class HoldingCompanyRepository : BaseRepositoryAsync<HoldingCompany>, IHoldingCompanyRepository
    {
        public HoldingCompanyRepository(DbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public async Task<IEnumerable<HoldingCompanyDTO>> GetAllHoldingCompaniesAsync()
        {
            return await RepositoryDbSet
                //take a list of objects iterate over it and return list of smt else
                .Select(hc => new HoldingCompanyDTO(hc.Id, hc.Name, hc.Address, hc.RegistrationNumber, hc.VatRegistration))
                .ToListAsync();
        }

        public async Task<IEnumerable<HoldingCompanyDTO>> GetHoldingCompanySubsidiariesAsync(int id)
        {
            return await RepositoryDbSet
                .Where(hc => hc.SubsidiaryId == id)
                .Select(hc => new HoldingCompanyDTO(hc.Id, hc.Name, hc.Address, hc.RegistrationNumber, hc.VatRegistration))
                .ToListAsync();
        }

        public async Task<IEnumerable<HoldingCompanyDTO>> GetOneHoldingCompany(int id)
        {
            return await RepositoryDbSet
                .Where(hc => hc.Id == id)
                .Select(hc =>
                    new HoldingCompanyDTO(hc.Id, hc.Name, hc.Address, hc.RegistrationNumber, hc.VatRegistration))
                .ToListAsync();
        }
    }
}