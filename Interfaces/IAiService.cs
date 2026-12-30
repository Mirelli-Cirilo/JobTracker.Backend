
using JobTracker.Backend.DTOs.Ai;

namespace JobTracker.Backend.Interfaces
{
    public interface IAiService
    {
        Task<AiAnalysisResponseDto> AnalyzeCompatibilityAsync(
            int userId,
            int jobApplicationId);
    }
}
