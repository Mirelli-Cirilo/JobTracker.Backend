
using System.Security.Claims;
using JobTracker.Backend.DTOs;
using JobTracker.Backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class JobApplicationsController : ControllerBase
    {
        private readonly IJobApplicationService _jobApplicationService;

        public JobApplicationsController(IJobApplicationService jobApplicationService)
        {
            _jobApplicationService = jobApplicationService;
        }

        private int GetLoggedUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedAccessException("Identificação do usuário inválida.");

            return userId;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetLoggedUserId();
            var applications = await _jobApplicationService.GetAllAsync(userId);

            return Ok(applications);
        }

        [HttpPost]
        public async Task<IActionResult> CreateJobApplication([FromBody] CreateJobApplicationDto createJobApplicationDto)
        {
            var userId = GetLoggedUserId();
            var result = await _jobApplicationService.CreateJobApplication(userId, createJobApplicationDto);

            return CreatedAtAction(
                nameof(GetJobApplicationById),
                new { id = result.Id },
                result
            );
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> GetJobApplicationById(int id)
        {
            var userId = GetLoggedUserId();
            var result = await _jobApplicationService.GetJobApplicationById(id, userId);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJobApplication(int id, [FromBody] CreateJobApplicationDto createJobApplicationDto)
        {
            var userId = GetLoggedUserId();
            var result = await _jobApplicationService.UpdateJobApplication(id, userId, createJobApplicationDto);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJobApplication(int id)
        {
            var userId = GetLoggedUserId();
            await _jobApplicationService.DeleteJobApplication(id, userId);

            return NoContent();
        }
    }
}
