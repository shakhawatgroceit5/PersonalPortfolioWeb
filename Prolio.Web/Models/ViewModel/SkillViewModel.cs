using System.ComponentModel.DataAnnotations;

namespace Prolio.Web.Models.ViewModel
{
    public class SkillViewModel
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Level { get; set; }
        public string Category { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
