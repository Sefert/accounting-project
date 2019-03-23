using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class BankRepository : BaseRepository<BankInfo>, IBankRepository
    {
        public BankRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}