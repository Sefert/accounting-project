using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.Repositories;
using Domain;
using DTO;


namespace Contracts.DAL.App.Repositories
{
    public interface IBankRepository : IRepositoryAsync<Bank>
    {
        Task<IEnumerable<BankDTO>> GetAllBanksAsync();
    }
}