using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class WarehouseRepository  : BaseRepositoryAsync<Warehouse>, IWarehouseRepository
    {
        public WarehouseRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<WareHouseDTO>> GetAllWarehousesAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}