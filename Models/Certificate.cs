using System.ComponentModel.DataAnnotations;

namespace yousssef.Models
{
    public class Certificate
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Certificate title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Issuer is required")]
        [StringLength(200)]
        public string Issuer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Issue date is required")]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(255)]
        public string? CertificateImage { get; set; }

        [Url]
        [StringLength(255)]
        public string? VerificationUrl { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
