using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Commodity : BaseEntity
    {
        [Required]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Must be between 3 and 255 character in length.")]
        public string ItemName { get; set; }
        
        [StringLength(255, ErrorMessage = "Must be less then 255 character in length.")]
        public string NetValue { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Amount { get; set; }
        
        [MaxLength(20)]
        public string UnitType { get; set; }
    }
}