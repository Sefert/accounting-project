using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class FiscalYearRepository : BaseRepositoryAsync<FiscalYear>, IFiscalYearRepository
    {
        public FiscalYearRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<FiscalYearDTO>> GetAllFiscalYearsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}