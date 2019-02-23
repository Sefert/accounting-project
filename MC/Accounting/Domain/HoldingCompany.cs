using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    public class HoldingCompany : BaseCompany
    {       
        [Required]
        [StringLength(40, ErrorMessage = "Must less then 40 letters")]
        public string RegistrationNumber { get; set; }
       
        [Required]
        [StringLength(40, ErrorMessage = "Must less then 40 letters")]
        public string VatRegistration { get; set; }       
        
        public ICollection<BankInfo> BankInfos { get; set; }
        public ICollection<Department> Departments { get; set; } 
        
        [InverseProperty("Subsidiary")]
        public ICollection<HoldingCompany> Subsidiaries { get; set; } 
        
        public int? SubsidiaryId { get; set; }
        public HoldingCompany Subsidiary { get; set; } 
        
        //[ForeignKey("HoldingCompanyId")]
        //public ICollection<HoldingCompany> Departments { get; set; } 
    }
}