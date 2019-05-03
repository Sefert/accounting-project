using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.Base.Repositories;
using DALAppDTO = DAL.App.DTO;

namespace Contracts.DAL.App.Repositories
{    
    public interface IHoldingCompanyRepository : IHoldingCompanyRepository<DALAppDTO.HoldingCompanyDTO>
    {
        //Task<List<DALAppDTO.ContactTypeWithContactCounts>> GetAllWithContactCountAsync();
    }
    public interface IHoldingCompanyRepository<TDALEntity> : IBaseRepositoryAsync<TDALEntity>
        where TDALEntity : class, new()
    {
        Task<IEnumerable<TDALEntity>> GetAllHoldingCompaniesAsync();
        Task<IEnumerable<TDALEntity>> GetHoldingCompanySubsidiariesAsync(int id);
        Task<IEnumerable<TDALEntity>> GetOneHoldingCompany(int id);
    }

}
