using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace yousssef.Models
{
    public class ProjectImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string ImagePath { get; set; } = string.Empty;

        public bool IsPrimary { get; set; }

        public int DisplayOrder { get; set; }

        // Foreign Key
        [Required]
        public int ProjectId { get; set; }

        // Navigation property
        [ForeignKey("ProjectId")]
        public Project Project { get; set; } = null!;
    }
}
