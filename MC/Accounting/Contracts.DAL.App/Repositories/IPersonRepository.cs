using Contracts.Repositories;

namespace Contracts.DAL.App.Repositories
{
    public interface IPersonRepository : IRepositoryAsync<Domain.Person>
    {
        
    }
}