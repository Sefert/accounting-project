using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Invoice : BaseEntity
    {    
        [Required]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Must be between 3 and 255 character in length.")]
        public string InvoiceNumber { get; set; }
        
        [Required]
        public DateTime InvoiceDate { get; set; }
        
        [Required]
        public DateTime DueDate { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string TotalAmount { get; set; }
        
        [MaxLength(5)]
        public string TaxationPercent { get; set; }
        
        [MaxLength(5)]
        public string DiscountPercent { get; set; }
        
        [Required]
        public Boolean TransactionConfirmed { get; set; }
        
        [Required]
        public byte[] Data { get; set; }
        
        public HoldingCompany HoldingCompany { get; set; }
        public Department Department { get; set; }
        public Person Person { get; set; }
        public Project Project { get; set; }
        
        public ICollection<Setting> Settings { get; set; }
        public ICollection<InvoiceRow> InvoiceRows { get; set; }
        
    }
}