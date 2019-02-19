using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Settings : BaseEntity
    {
        //Preliminary, may change during the course!!!

        [Required]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Must be between 3 and 255 character in length.")]
        public string FileName { get; set; }
        
        [Required]
        [StringLength(100)]
        public string ContentType { get; set; }
        
        [Required]
        public byte[] Data { get; set; }
    }
}