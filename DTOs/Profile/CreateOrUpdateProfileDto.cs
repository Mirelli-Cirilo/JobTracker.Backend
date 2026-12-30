using System.ComponentModel.DataAnnotations;

namespace JobTracker.Backend.DTOs.Profile
{
    public class CreateOrUpdateProfileDto
    {
        [Required]
        [MaxLength(100)]
        public string DesiredRole { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Skills { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string Experience { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Education { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? AdditionalInformation { get; set; }
    }
}