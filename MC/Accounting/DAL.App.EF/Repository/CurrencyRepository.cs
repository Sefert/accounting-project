using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class CurrencyRepository : BaseRepositoryAsync<Currency>, ICurrencyRepository
    {
        public CurrencyRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}