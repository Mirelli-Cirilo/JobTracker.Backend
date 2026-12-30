
namespace JobTracker.Backend.DTOs.Ai
{
    public class AiAnalysisResponseDto
    {
        public int CompatibilityScore { get; set; }

        public string ScoreJustification { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public List<string> MatchingSkills { get; set; } = new();

        public List<string> MissingSkills { get; set; } = new();

        public List<string> MissingRequirements { get; set; } = new();

        public List<string> Recommendations { get; set; } = new();
    }
}
