using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class WarehouseRepository  : BaseRepositoryAsync<Warehouse>, IWarehouseRepository
    {
        public WarehouseRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}