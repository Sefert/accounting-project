using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public abstract class BaseWarehouse : BaseCommodity
    {
        [Required]
        [MaxLength(50)]
        public string Amount { get; set; }
    }
}