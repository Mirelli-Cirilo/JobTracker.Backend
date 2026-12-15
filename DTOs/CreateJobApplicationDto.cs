using JobTracker.Backend.Models;
using System.ComponentModel.DataAnnotations;

namespace JobTracker.Backend.DTOs
{
    public class CreateJobApplicationDto
    {
        [Required]
        [MaxLength(100)]
        public string Enterprise { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Position { get; set; } = string.Empty;

        [MaxLength(700)]
        public string PositionDescription { get; set; } = string.Empty;

        [EnumDataType(typeof(ApplicationStatus))]
        public ApplicationStatus Status { get; set; }

        public bool Network { get; set; }

        public bool HasFeedback { get; set; }

        [MaxLength(1000)]
        public string? FeedbackDescription { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; }
    }
}