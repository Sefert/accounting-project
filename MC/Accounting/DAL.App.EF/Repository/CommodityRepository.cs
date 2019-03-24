using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class CommodityRepository : BaseRepository<Commodity>, ICommodityRepository
    {
        public CommodityRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}