using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace TadawulAcademy.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class AppUser
    {
        public int Id { get; set; }

        [Required, StringLength(40)]
        public string FullName { get; set; } = "";

        [Required, StringLength(100)]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [StringLength(20)]
        public string Level { get; set; } = "beginner";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<WatchItem> WatchItems { get; set; } = new List<WatchItem>();
    }
}
