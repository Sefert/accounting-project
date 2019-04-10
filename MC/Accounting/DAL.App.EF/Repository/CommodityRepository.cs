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
    public class CommodityRepository : BaseRepositoryAsync<Commodity>, ICommodityRepository
    {
        public CommodityRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public async Task<IEnumerable<CommodityDTO>> GetAllCommoditiesAsync()
        {
            return await RepositoryDbSet
                .Select(commodity => new CommodityDTO(commodity.ItemName, commodity.NetValue, commodity.UnitType, commodity.Id))
                .ToListAsync();
        }
    }
}