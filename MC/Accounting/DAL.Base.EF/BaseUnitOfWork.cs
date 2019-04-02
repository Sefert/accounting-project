using System;
using System.Threading.Tasks;
using Contracts;
using Contracts.DAL.Base;
using Contracts.DAL.Base.Helpers;
using Contracts.DAL.Base.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DAL.Base.EF
{
    public class BaseUnitOfWork : IBaseUnitOfWork
    {
        protected readonly DbContext UnitOfWorkDbContext;
        protected readonly IRepositoryProvider RepositoryProvider;
        
        public BaseUnitOfWork(DbContext dataContext, IRepositoryProvider repositoryProvider)
        {
            UnitOfWorkDbContext = dataContext ?? throw new ArgumentNullException(nameof(dataContext));
            RepositoryProvider = repositoryProvider;
        }

        public IBaseRepositoryAsync<TEntity> BaseRepository<TEntity>() where TEntity : class, IBaseEntity, new() =>
            RepositoryProvider.GetRepositoryForEntity<TEntity>();
        
        public BaseUnitOfWork(DbContext unitOfWorkDbContext)
        {
            UnitOfWorkDbContext = unitOfWorkDbContext;
        }
              
        public async Task<int> SaveChangesAsync()
        {
            return await UnitOfWorkDbContext.SaveChangesAsync();
        }

        public int SaveChanges()
        {
            return UnitOfWorkDbContext.SaveChanges();
        }
    }
}