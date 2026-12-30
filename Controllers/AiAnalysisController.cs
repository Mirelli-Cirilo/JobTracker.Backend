
using JobTracker.Backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobTracker.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AiAnalysisController : ControllerBase
    {
        private readonly IAiService _aiService;

        public AiAnalysisController(IAiService aiService)
        {
            _aiService = aiService;
        }

        private int GetLoggedUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpPost("{jobApplicationId}")]
        public async Task<IActionResult> AnalyzeCompatibility(
            int jobApplicationId)
        {
            var userId = GetLoggedUserId();

            var result = await _aiService.AnalyzeCompatibilityAsync(
                userId,
                jobApplicationId);

            return Ok(result);
        }
    }
}
