using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.Base.Repositories;
using DALAppDTO = DAL.App.DTO;

namespace Contracts.DAL.App.Repositories
{    
    public interface IHoldingCompanyRepository : IHoldingCompanyRepository<DALAppDTO.HoldingCompanyDTO>
    {
        //Task<List<DALAppDTO.ContactTypeWithContactCounts>> GetAllWithContactCountAsync();
        Task<IEnumerable<DALAppDTO.HoldingCompanyDTO>> GetAllHoldingCompaniesAsync();
    }
    public interface IHoldingCompanyRepository<TDALEntity> : IBaseRepository<TDALEntity>
        where TDALEntity : class, new()
    {        
        Task<IEnumerable<TDALEntity>> GetHoldingCompanyWithSubsidiariesAsync();
        Task<IEnumerable<TDALEntity>> GetOneHoldingCompany(int id);
    }

}
