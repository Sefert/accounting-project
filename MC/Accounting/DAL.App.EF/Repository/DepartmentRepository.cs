using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class DepartmentRepository : BaseRepositoryAsync<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}