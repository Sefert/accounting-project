using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Contracts.DAL.Base;
using Contracts.DAL.Base.Repositories;
using Contracts.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DAL.Base.EF.Repositories
{
    public class BaseRepositoryAsync<TEntity> : BaseRepositoryAsync<TEntity, int>
        where TEntity : class, IBaseEntity, new()    
    {
        public BaseRepositoryAsync(DbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }

    public class BaseRepositoryAsync<TEntity, TKey> : IBaseRepositoryAsync<TEntity, TKey>
        where TEntity : class, IBaseEntity<TKey>, new()
        where TKey : struct, IComparable
    {
        protected readonly DbContext RepositoryDbContext;
        protected readonly DbSet<TEntity> RepositoryDbSet;
        
        public BaseRepositoryAsync(DbContext repositoryDbContext)
        {
            RepositoryDbContext = repositoryDbContext;
            RepositoryDbSet = RepositoryDbContext.Set<TEntity>();
        }
        public virtual TEntity Update(TEntity entity)
        {
            return RepositoryDbSet.Update(entity).Entity;
        }

        public virtual void Remove(TEntity entity)
        {
            RepositoryDbSet.Remove(entity);
        }

        public virtual void Remove(params object[] id)
        {
            Remove(FindAsync(id).Result);
        }

        public virtual async Task<IEnumerable<TEntity>> AllAsync()
        {
            var recordCount = await RepositoryDbSet.CountAsync();
            if (recordCount > 100)
            {
                throw new DataException($"Too many records {recordCount}/100 in response, aborting");
            }
            return await RepositoryDbSet.ToListAsync();
        }

        public virtual async Task<TEntity> FindAsync(params object[] id)
        {
            return await RepositoryDbSet.FindAsync(id);
        }

        public virtual async Task AddAsync(TEntity entity)
        {
            await RepositoryDbSet.AddAsync(entity);
        }
    }
}