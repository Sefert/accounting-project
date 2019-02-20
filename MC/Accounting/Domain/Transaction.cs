using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Transaction : StatementSheet
    {       
        [Required]
        public DateTime TransactionDate { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Amount { get; set; }
        
        [Required]
        public byte[] Data { get; set; }
        
    }
}