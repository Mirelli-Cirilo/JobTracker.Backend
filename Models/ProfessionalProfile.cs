
namespace JobTracker.Backend.Models
{
    public class ProfessionalProfile
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public string DesiredRole { get; set; } = string.Empty;

        public string Skills { get; set; } = string.Empty;

        public string Experience { get; set; } = string.Empty;

        public string Education { get; set; } = string.Empty;

        public string? AdditionalInformation { get; set; }
    }
}
