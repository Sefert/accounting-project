using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class ProjectRepository : BaseRepositoryAsync<Project>, IProjectRepository
    {
        public ProjectRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}