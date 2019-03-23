using Contracts.Repositories;
using Domain;


namespace Contracts.DAL.App.Repositories
{
    public interface IBankRepository : IRepositoryAsync<BankInfo>
    {
        
    }
}