using System.ComponentModel.DataAnnotations;

namespace TadawulAcademy.Models
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "Your name must have 3 to 40 letters.")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email, like name@example.com.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Please choose a password.")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "The password needs at least 8 characters.")]
        [RegularExpression(@"^(?=.*\d).+$", ErrorMessage = "The password needs at least one number.")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Please type the password again.")]
        [Compare("Password", ErrorMessage = "The two passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";

        [Required(ErrorMessage = "Please choose your experience.")]
        public string Level { get; set; } = "";

        [Range(typeof(bool), "true", "true", ErrorMessage = "Please tick the box to continue.")]
        public bool AcceptTerms { get; set; }
    }
}
