using System.ComponentModel.DataAnnotations;

namespace TadawulAcademy.Models
{
    public class WatchItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the ticker.")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "The ticker must be exactly 4 digits, like 2222.")]
        public string Ticker { get; set; } = "";

        [Required(ErrorMessage = "Please enter the company name.")]
        [StringLength(60)]
        public string Company { get; set; } = "";

        [StringLength(200)]
        public string? Note { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.Now;

        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
