using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Transaction
    {
        [Required]
        [MaxLength(30)]
        public string Type { get; set; }
        
        [Required]
        public DateTime TransactionDate { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Amount { get; set; }
        
        [Required]
        public Boolean Confirmed { get; set; }
        
        [Required]
        public byte[] Data { get; set; }
        
        public ICollection<Settings> Settings { get; set; }
    }
}