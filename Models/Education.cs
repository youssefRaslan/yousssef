using System.ComponentModel.DataAnnotations;

namespace yousssef.Models
{
    public class Education
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "University name is required")]
        [StringLength(200)]
        public string UniversityName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Degree is required")]
        [StringLength(200)]
        public string Degree { get; set; } = string.Empty;

        [StringLength(10)]
        public string? GPA { get; set; }

        [Required(ErrorMessage = "Start year is required")]
        public int StartYear { get; set; }

        [Required(ErrorMessage = "End year is required")]
        public int EndYear { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
