using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class BankInfo : BaseEntity
    {
        [Required]
        [StringLength(255, ErrorMessage = "Must be less then 255 characters")]
        public string Name { get; set; }
        
        [Required]
        [StringLength(100, ErrorMessage = "Must be less then 100 characters")]
        public string Account { get; set; }     
        
        public string Iban { get; set; } 
        
        public string SwiftBic { get; set; } 
        
        public int? HoldingCompanyId { get; set; }
        public HoldingCompany HoldingCompany { get; set; }
    }
}