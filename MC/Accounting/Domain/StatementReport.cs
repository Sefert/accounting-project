using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class StatementReport : BaseEntity
    {               
        [Required]
        [MaxLength(15)]
        public string Amount { get; set; }

        public int FiscalYearId { get; set; }
        public FiscalYear FiscalYear { get; set; }
        
        public int? StatementSheetId { get; set; }
        public StatementSheet StatementSheet { get; set; }
        
        public ICollection<Transaction> Transactions { get; set; }
    }
}