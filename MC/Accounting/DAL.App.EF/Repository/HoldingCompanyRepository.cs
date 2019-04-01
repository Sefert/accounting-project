using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using Contracts.DAL.Base.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class HoldingCompanyRepository : BaseRepositoryAsync<HoldingCompany>, IHoldingCompanyRepository
    {
        public HoldingCompanyRepository(DbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

    }
}