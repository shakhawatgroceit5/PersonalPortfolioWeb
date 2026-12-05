using System.ComponentModel.DataAnnotations;

namespace Prolio.Web.Models.ViewModel
{
    public class SignupViewModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter your username")]
        public string Username { get; set; } = "";
        [Required(ErrorMessage = "Please enter your email")]
        [RegularExpression(@"[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}", ErrorMessage = "Please enter your Valid Email")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please enter your mobile number")]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Mobile number is not Valid.")]

        public long Mobile { get; set; }
        [Required(ErrorMessage = "Please enter your password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
        [Required(ErrorMessage = "Please confirm your password")]
        [Compare("Password", ErrorMessage = "Confirm Passwords do not match")]
        public string ConfirmPassword { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
