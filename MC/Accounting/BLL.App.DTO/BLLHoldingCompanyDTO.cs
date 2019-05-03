using System.Collections.Generic;
using Contracts.DAL.Base;
using Domain;


namespace BLL.App.DTO
{
    public class BLLHoldingCompanyDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string RegistrationNumber { get; set; }
        public string VatRegistration { get; set; }                
        public HoldingCompany HoldingCompany { get; set; }  
        
        public HoldingCompany Subsidiary { get; set; } 
        
        /*public BLLHoldingCompanyDTO(int id, string name, string address, string registrationNumber, string vatRegistration)
        {
            Id = id;
            Name = name;
            Address = address;
            RegistrationNumber = registrationNumber;
            VatRegistration = vatRegistration;
        }
        
        public BLLHoldingCompanyDTO(HoldingCompany holdingCompany)
        {
            HoldingCompany = holdingCompany;
        }*/
    }
}