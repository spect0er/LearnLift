using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit III: Strongly typed ViewModel for Login form with Data Annotations
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
