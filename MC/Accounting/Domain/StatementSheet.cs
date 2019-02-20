using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class StatementSheet : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string CostItem { get; set; }
        
        [Required]
        [MaxLength(16)]
        public string TransactionCode { get; set; }
    }
}