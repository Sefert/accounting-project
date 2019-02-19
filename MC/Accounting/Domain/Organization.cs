using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Organization : BaseEntity
    {
        [Required]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Must be between 3 and 255 character in length.")]
        public string Name { get; set; }
        
        //public string Responsibleperson { get; set; }
        
        public ICollection<Settings> Settings { get; set; }
        public ICollection<BankInfo> BankInfos { get; set; }
        public ICollection<Department> Departments { get; set; } 
    }
}