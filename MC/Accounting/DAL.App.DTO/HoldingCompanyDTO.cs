using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain;

namespace DAL.App.DTO
{
    public class HoldingCompanyDTO
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100, ErrorMessage = "Must be less then 100 letters")]
        public string Name { get; set; }
        
        [Required]
        [StringLength(100, ErrorMessage = "Must be less then 100 letters")]
        public string Address { get; set; }
        
        [Required]
        [StringLength(40, ErrorMessage = "Must less then 40 letters")]
        public string RegistrationNumber { get; set; }
       
        [Required]
        [StringLength(40, ErrorMessage = "Must less then 40 letters")]
        public string VatRegistration { get; set; }       
        
        //public ICollection<Bank> BankInfos { get; set; }
        //public ICollection<Department> Departments { get; set; } 
        
        //[JsonIgnore]
        //[InverseProperty("Subsidiary")]
        //public ICollection<HoldingCompany> Subsidiaries { get; set; } 
        
        public int? SubsidiaryId { get; set; }
        public HoldingCompanyDTO Subsidiary { get; set; } 
        

        /*public ICollection<Setting> Settings { get; set; }
        public ICollection<Invoice> Invoices { get; set; } 
        public ICollection<Project> Projects { get; set; } 
        public ICollection<Warehouse> Warehouses { get; set; } 
        public ICollection<FiscalYear> FiscalYears { get; set; } 
        public ICollection<CompanyPerson> CompanyPersons { get; set; } 
        public ICollection<Commodity> Commodities { get; set; } 
        public ICollection<StatementSheet> StatementSheets { get; set; }*/
        
        
        /*public int Id { get; set; }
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

        public HoldingCompanyDTO()
        {
        }*/
    }
}