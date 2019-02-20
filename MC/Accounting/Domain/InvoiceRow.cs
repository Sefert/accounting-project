using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class InvoiceRow : Commodity
    {     
        [MaxLength(5)]
        public string DiscountPercent { get; set; }
        
        public Person Person { get; set; }
        public Project Project { get; set; }
        [Required]
        public StatementSheet Statement { get; set; }
        
        public ICollection<Transaction> Transactions { get; set; }
    }
}