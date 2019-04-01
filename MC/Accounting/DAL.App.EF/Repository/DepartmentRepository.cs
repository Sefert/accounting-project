using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class DepartmentRepository : BaseRepositoryAsync<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}