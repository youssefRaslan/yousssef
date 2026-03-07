using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace yousssef.ViewModels
{
    public class ProfileViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50)]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bio is required")]
        [StringLength(1000)]
        [Display(Name = "Bio / About Me")]
        public string Bio { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Location")]
        public string? Location { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [StringLength(100)]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Profile Image")]
        public IFormFile? ProfileImageFile { get; set; }

        public string? ExistingProfileImage { get; set; }

        [Display(Name = "CV/Resume")]
        public IFormFile? CVFile { get; set; }

        public string? ExistingCVPath { get; set; }

        [Url]
        [StringLength(255)]
        [Display(Name = "Facebook URL")]
        public string? FacebookUrl { get; set; }

        [Url]
        [StringLength(255)]
        [Display(Name = "GitHub URL")]
        public string? GitHubUrl { get; set; }

        [Url]
        [StringLength(255)]
        [Display(Name = "LinkedIn URL")]
        public string? LinkedInUrl { get; set; }

        [Url]
        [StringLength(255)]
        [Display(Name = "TikTok URL")]
        public string? TikTokUrl { get; set; }
    }
}
