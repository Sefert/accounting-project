using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    public class Commodity : BaseEntity
    {
        [Required]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Must be between 3 and 255 character in length.")]
        public string ItemName { get; set; }
        
        [Required]
        [StringLength(15, ErrorMessage = "Must be less then 15 character in length.")]
        public string NetValue { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string UnitType { get; set; }
        
        public int? HoldingCompanyId { get; set; }
        public HoldingCompany HoldingCompany { get; set; }
        
        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
        
        public int? CommodityId { get; set; }
        public Commodity Commodities { get; set; }
        
        [InverseProperty("Commodity")]
        public ICollection<Commodity> CommodityList { get; set; } 
        public ICollection<Warehouse> ItemList{ get; set; }
        public ICollection<Warehouse> InvoiceRowList{ get; set; }
        public ICollection<Setting> Settings{ get; set; }
    }
}