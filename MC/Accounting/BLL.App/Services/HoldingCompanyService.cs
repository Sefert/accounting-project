using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL.App.DTO;
using BLL.App.Mappers;
using BLL.Base.Services;
using Contracts.BLL.App.Services;
using Contracts.BLL.Base.Mappers;
using Contracts.DAL.App;
using Contracts.DAL.App.Repositories;
using DAL.App.DTO;

namespace BLL.App.Services
{
    public class HoldingCompanyService  : BaseEntityService<BLL.App.DTO.BLLHoldingCompanyDTO, DAL.App.DTO.HoldingCompanyDTO, IAppUnitOfWork>, IHoldingCompanyService
    {
        public HoldingCompanyService(IAppUnitOfWork uow) : base(uow, new BLLHoldingCompanyMapper())
        {
            ServiceRepository = Uow.HoldingCompanies;
        }

        public async Task<IEnumerable<BLLHoldingCompanyDTO>> GetAllHoldingCompaniesAsync()
        {
            return (await Uow.HoldingCompanies.GetAllHoldingCompaniesAsync()).Select(e => BLLHoldingCompanyMapper.MapFromDAL(e));
        }

        public async Task<IEnumerable<BLLHoldingCompanyDTO>> GetHoldingCompanyWithSubsidiariesAsync()
        {
            throw new System.NotImplementedException();
        }

        public async Task<IEnumerable<BLLHoldingCompanyDTO>> GetHoldingCompanySubsidiariesAsync(int id)
        {
            throw new System.NotImplementedException();
        }

        public async Task<BLLHoldingCompanyDTO> GetOneHoldingCompany(int id)
        {
            return BLLHoldingCompanyMapper.MapFromDAL(await Uow.HoldingCompanies.GetOneHoldingCompany(id));
        }
    }

}