using JobTracker.Backend.Models;

namespace JobTracker.Backend.DTOs
{
    public class JobApplicationResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Enterprise { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string PositionDescription { get; set; } = string.Empty;
        public ApplicationStatus Status { get; set; }
        public bool Network { get; set; }
        public bool HasFeedback { get; set; }
        public string FeedbackDescription { get; set; } = string.Empty;
        public DateTime ApplicationDate { get; set; }
    }
}
