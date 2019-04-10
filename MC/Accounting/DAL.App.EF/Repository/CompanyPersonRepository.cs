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
    public class CompanyPersonRepository : BaseRepositoryAsync<CompanyPerson>, ICompanyPersonRepository 
    {
        public CompanyPersonRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public async Task<IEnumerable<CompanyPersonDTO>> GetAllCompanyPersonsAsync()
        {
            return await RepositoryDbSet
                //take a list of objects iterate over it and return list of smt else
                .Select(cp => new CompanyPersonDTO(cp.Id, cp.StartDate, cp.EndDate))
                .ToListAsync();
        }
    }
}