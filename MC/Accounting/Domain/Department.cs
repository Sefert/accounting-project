using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Department : BaseEntity
    {
        [Required]
        [StringLength(255, ErrorMessage = "Must less then 100 letters")]
        public string Name { get; set; }
        
        [Required]
        [StringLength(255, ErrorMessage = "Must less then 100 letters")]
        public string Address { get; set; }
        
        public ICollection<Settings> Settings { get; set; }
    }
}