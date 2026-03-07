using System.ComponentModel.DataAnnotations;

namespace yousssef.ViewModels
{
    public class ProjectViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [StringLength(200)]
        [Display(Name = "Project Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Technologies are required")]
        [StringLength(500)]
        [Display(Name = "Technologies (comma separated)")]
        public string Technologies { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(100)]
        [Display(Name = "Category")]
        public string Category { get; set; } = string.Empty;

        [Url]
        [StringLength(255)]
        [Display(Name = "GitHub Link")]
        public string? GitHubLink { get; set; }

        [Url]
        [StringLength(255)]
        [Display(Name = "Live Demo Link")]
        public string? LiveDemoLink { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Project Images")]
        public List<IFormFile>? ImageFiles { get; set; }

        public List<string>? ExistingImages { get; set; }
    }
}
