using Contracts.DAL.Base.Repositories;

namespace Contracts.DAL.App.Repositories
{
    public interface IPersonRepository : IBaseRepositoryAsync<Domain.Person>
    {
        
    }
}