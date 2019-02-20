using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Transaction : Warehouse
    {       
        [Required]
        public DateTime? TransactionDate { get; set; } 
        
        [Required] 
        public StatementReport StatementReport { get; set; }
         
        public Warehouse Warehouse { get; set; }        
        public InvoiceRow InvoiceRow { get; set; }      
        public Invoice Invoice{ get; set; }
        
    }
}