using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class InvoiceRow
    {
        [Required]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Must be between 3 and 255 character in length.")]
        public string ItemName { get; set; }
        
        [Required]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Must be between 3 and 255 character in length.")]
        public string ItemValue { get; set; }
        
        public string VAT { get; set; }
    }
}