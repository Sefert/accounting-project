using System.Collections.Generic;
using Domain;

namespace DTO
{
    public class HoldingCompanyDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string RegistrationNumber { get; set; }
        public string VatRegistration { get; set; }                
        public HoldingCompany HoldingCompany { get; set; }  
        
        public HoldingCompany Subsidiary { get; set; } 
        
        public HoldingCompanyDTO(int id, string name, string address, string registrationNumber, string vatRegistration)
        {
            Id = id;
            Name = name;
            Address = address;
            RegistrationNumber = registrationNumber;
            VatRegistration = vatRegistration;
        }
        
        public HoldingCompanyDTO(HoldingCompany holdingCompany)
        {
            HoldingCompany = holdingCompany;
        }

        
    }
}