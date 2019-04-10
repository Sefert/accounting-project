using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class ProjectRepository : BaseRepositoryAsync<Project>, IProjectRepository
    {
        public ProjectRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<ProjectDTO>> GetAllProjectsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}