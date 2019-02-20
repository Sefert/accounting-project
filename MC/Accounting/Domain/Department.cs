using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Department : BaseEntity
    {
        [Required]
        [StringLength(255, ErrorMessage = "Must be less then 255 letters")]
        public string Name { get; set; }
        
        [Required]
        [StringLength(255, ErrorMessage = "Must be less then 255 letters")]
        public string Address { get; set; }
        
        public ICollection<Settings> Settings { get; set; }
        public ICollection<Invoice> Invoices { get; set; } 
        public ICollection<Person> Persons { get; set; } 
        public ICollection<Project> Projects { get; set; } 
    }
}