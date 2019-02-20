using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class StatementReport : StatementSheet
    {               
        [Required]
        [MaxLength(15)]
        public string Amount { get; set; }

        [Required]
        public FiscalYear FiscalYear { get; set; }
        [Required]
        public StatementSheet StatementSheet { get; set; }
        
        public ICollection<Transaction> Transactions { get; set; }
    }
}