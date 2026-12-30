
namespace JobTracker.Backend.DTOs.Profile
{
    public class ProfessionalProfileResponseDto
    {
        public int Id { get; set; }

        public string DesiredRole { get; set; } = string.Empty;

        public string Skills { get; set; } = string.Empty;

        public string Experience { get; set; } = string.Empty;

        public string Education { get; set; } = string.Empty;

        public string? AdditionalInformation { get; set; }
    }
}
