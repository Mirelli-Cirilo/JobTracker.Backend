namespace JobTracker.Backend.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();

        public ProfessionalProfile? ProfessionalProfile { get; set; }
    }
}