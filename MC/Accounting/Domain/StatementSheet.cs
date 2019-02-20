using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class StatementSheet : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Tally { get; set; }
        
        [Required]
        [MaxLength(16)]
        public string TransactionCode { get; set; }
        
        public HoldingCompany HoldingCompany { get; set; }
        public Department Department { get; set; }
    }
}