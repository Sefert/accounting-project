using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Contracts.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DAL.Base.EF.Repositories
{
    public class BaseRepository<TEntity> : IRepositoryAsync<TEntity>
        where TEntity : class, new()    
    {
        protected DbContext RepositoryDbContext;
        protected DbSet<TEntity> RepositoryDbSet;
        
        public BaseRepository(DbContext repositoryDbContext)
        {
            RepositoryDbContext = RepositoryDbContext;
            RepositoryDbSet = RepositoryDbContext.Set<TEntity>();
        }
        public TEntity Update(TEntity entity)
        {
            return RepositoryDbSet.Update(entity).Entity;
        }

        public void Remove(TEntity entity)
        {
            RepositoryDbSet.Remove(entity);
        }

        public void Remove(params object[] id)
        {
            Remove(FindAsync(id).Result);
        }

        public async Task<IEnumerable<TEntity>> AllAsync()
        {
            var recordCount = await RepositoryDbSet.CountAsync();
            if (recordCount > 100)
            {
                throw new DataException($"Too many records {recordCount}/100 in response, aborting");
            }
            return await RepositoryDbSet.ToListAsync();
        }

        public async Task<TEntity> FindAsync(params object[] id)
        {
            return await RepositoryDbSet.FindAsync(id);
        }

        public async Task AddAsync(TEntity entity)
        {
            await RepositoryDbSet.AddAsync(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await RepositoryDbContext.SaveChangesAsync();
        }
    }
}