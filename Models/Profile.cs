using System.ComponentModel.DataAnnotations;

namespace yousssef.Models
{
    public class Profile
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bio is required")]
        [StringLength(1000)]
        public string Bio { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Location { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ProfileImage { get; set; }

        [StringLength(255)]
        public string? CVPath { get; set; }

        // Social Media Links
        [Url]
        [StringLength(255)]
        public string? FacebookUrl { get; set; }

        [Url]
        [StringLength(255)]
        public string? GitHubUrl { get; set; }

        [Url]
        [StringLength(255)]
        public string? LinkedInUrl { get; set; }

        [Url]
        [StringLength(255)]
        public string? TikTokUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
