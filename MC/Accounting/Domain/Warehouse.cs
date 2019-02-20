using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Warehouse : Commodity
    {
        [Required]
        [MaxLength(50)]
        public string Amount { get; set; }
        
        [Required]
        public Commodity Commodity { get; set; }
        
        public HoldingCompany HoldingCompany { get; set; }
        public Department Department { get; set; }       
    }
}