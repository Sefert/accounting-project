using System.Threading.Tasks;
using Contracts.DAL.Base;
using Contracts.DAL.Base.Repositories;

namespace Contracts
{
    public interface IBaseUnitOfWork
    {
        IBaseRepository<TDALEntity> BaseRepository<TDALEntity, TDomainEntity>()
                    where TDomainEntity : class, IDomainEntity, new()
                    where TDALEntity : class, new();
                
        Task<int> SaveChangesAsync();
        int SaveChanges();
    }
}