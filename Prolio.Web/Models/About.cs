using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prolio.Web.Models
{
    public class About
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Path { get; set; } = "";
        [NotMapped]
        [Display(Name="Choose Image")]
        public IFormFile? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    }
}
