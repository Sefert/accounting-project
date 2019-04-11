using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.Base.Repositories;
using Domain;
using DTO;

namespace Contracts.DAL.App.Repositories
{
    public interface IHoldingCompanyRepository : IBaseRepositoryAsync<HoldingCompany>
    {
        Task<IEnumerable<HoldingCompanyDTO>> GetAllHoldingCompaniesAsync();
        Task<IEnumerable<HoldingCompanyDTO>> GetHoldingCompanySubsidiariesAsync(int id);
        Task<IEnumerable<HoldingCompanyDTO>> GetOneHoldingCompany(int id);
    }
}
