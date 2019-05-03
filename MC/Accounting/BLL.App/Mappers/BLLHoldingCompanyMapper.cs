using System;
using Contracts.BLL.Base.Mappers;
using Contracts.DAL.Base.Mappers;
using internalDTO = DAL.App.DTO;
using externalDTO = BLL.App.DTO;

namespace BLL.App.Mappers
{
    public class BLLHoldingCompanyMapper : IBaseBLLMapper
    {
        public TOutObject Map<TOutObject>(object inObject)
            where TOutObject : class
        {
            if (typeof(TOutObject) == typeof(externalDTO.BLLHoldingCompanyDTO))
            {
                return MapFromDomain((internalDTO.HoldingCompanyDTO) inObject) as TOutObject;
            }

            if (typeof(TOutObject) == typeof(internalDTO.HoldingCompanyDTO))
            {
                return MapFromDAL((externalDTO.BLLHoldingCompanyDTO) inObject) as TOutObject;
            }

            throw new InvalidCastException($"No conversion from {inObject.GetType().FullName} to {typeof(TOutObject).FullName}");
        }


        public static externalDTO.BLLHoldingCompanyDTO MapFromDomain(internalDTO.HoldingCompanyDTO holdingCompany)
        {
            var res = holdingCompany == null ? null : new externalDTO.BLLHoldingCompanyDTO()
            {
                Id = holdingCompany.Id,
                Name = holdingCompany.Name,
                Address = holdingCompany.Address,
                RegistrationNumber = holdingCompany.RegistrationNumber,
                VatRegistration = holdingCompany.VatRegistration,
            };

            return res;
        }
        
        public static internalDTO.HoldingCompanyDTO MapFromDAL(externalDTO.BLLHoldingCompanyDTO holdingCompany)
        {
            var res = holdingCompany == null ? null : new internalDTO.HoldingCompanyDTO()
            {
                Id = holdingCompany.Id,
                Name = holdingCompany.Name,
                Address = holdingCompany.Address,
                RegistrationNumber = holdingCompany.RegistrationNumber,
                VatRegistration = holdingCompany.VatRegistration,
            };

            return res;
        }
    }
}