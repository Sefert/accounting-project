using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class CompanyPerson : BaseEntity
    {
        [Required]
        public DateTime StartDate { get; set; }
        
        public DateTime EndDate { get; set; }
        
        [Required]
        public Person Person { get; set; }

        public HoldingCompany HoldingCompany { get; set; }
        public Department Department { get; set; }
    }
}