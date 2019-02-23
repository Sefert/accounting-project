using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class HoldingCompany : Department
    {       
        [Required]
        [StringLength(40, ErrorMessage = "Must less then 40 letters")]
        public string RegistrationNumber { get; set; }
       
        [Required]
        [StringLength(40, ErrorMessage = "Must less then 40 letters")]
        public string VatRegistration { get; set; }       
        
        //public int? HoldingCompanyId { get; set; }
        //public HoldingCompany Subsidiary { get; set; }
        
        public ICollection<BankInfo> BankInfos { get; set; }
        public ICollection<Department> Departments { get; set; } 
        public ICollection<HoldingCompany> Subsidiaries { get; set; } 
    }
}