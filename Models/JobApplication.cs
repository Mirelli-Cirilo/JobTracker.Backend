namespace JobTracker.Backend.Models
{
    public class JobApplication
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string Enterprise { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string PositionDescription { get; set; } = string.Empty;
        public ApplicationStatus Status { get; set; }
        public bool Network { get; set; }
        public bool HasFeedback { get; set; }
        public string? FeedbackDescription { get; set; }
        public DateTime ApplicationDate { get; set; }
    }
}
