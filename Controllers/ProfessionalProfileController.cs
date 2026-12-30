
using JobTracker.Backend.DTOs.Profile;
using JobTracker.Backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobTracker.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfessionalProfileController : ControllerBase
    {
        private readonly IProfessionalProfileService _profileService;

        public ProfessionalProfileController(IProfessionalProfileService profileService)
        {
            _profileService = profileService;
        }

        private int GetLoggedUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetLoggedUserId();

            var profile = await _profileService.GetByUserIdAsync(userId);

            if (profile == null)
            {
                return NotFound(new { message = "Professional profile not found." });
            }

            return Ok(profile);
        }

        [HttpPut]
        public async Task<IActionResult> CreateOrUpdateProfile(
            CreateOrUpdateProfileDto profileDto)
        {
            var userId = GetLoggedUserId();

            var profile = await _profileService.CreateOrUpdateAsync(userId, profileDto);

            return Ok(profile);
        }
    }
}
