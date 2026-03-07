using System.ComponentModel.DataAnnotations;

namespace yousssef.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Technologies are required")]
        [StringLength(500)]
        public string Technologies { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Url]
        [StringLength(255)]
        public string? GitHubLink { get; set; }

        [Url]
        [StringLength(255)]
        public string? LiveDemoLink { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<ProjectImage> Images { get; set; } = new List<ProjectImage>();
    }
}
