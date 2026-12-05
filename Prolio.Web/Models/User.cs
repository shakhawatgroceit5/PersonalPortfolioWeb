using System.ComponentModel.DataAnnotations;

namespace Prolio.Web.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = string.Empty;
        public long Mobile { get; set; }
        public string Password { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
