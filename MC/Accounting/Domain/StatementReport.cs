using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class StatementReport : StatementSheet
    {               
        [Required]
        [MaxLength(100)]
        public string Amount { get; set; }      
    }
}