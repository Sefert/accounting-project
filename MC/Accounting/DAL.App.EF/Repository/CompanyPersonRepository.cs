using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class CompanyPersonRepository : BaseRepository<CompanyPerson>, ICompanyPersonRepository 
    {
        public CompanyPersonRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}