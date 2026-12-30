
using JobTracker.Backend.DTOs.Profile;
using JobTracker.Backend.Interfaces;
using JobTracker.Backend.Models;

namespace JobTracker.Backend.Services
{
    public class ProfessionalProfileService : IProfessionalProfileService
    {
        private readonly IProfessionalProfileRepository _repository;

        public ProfessionalProfileService(IProfessionalProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProfessionalProfileResponseDto?> GetByUserIdAsync(int userId)
        {
            var profile = await _repository.GetByUserIdAsync(userId);

            if (profile == null)
            {
                return null;
            }

            return MapToResponse(profile);
        }

        public async Task<ProfessionalProfileResponseDto> CreateOrUpdateAsync(
            int userId,
            CreateOrUpdateProfileDto profileDto)
        {
            var profile = await _repository.GetByUserIdAsync(userId);

            if (profile == null)
            {
                profile = new ProfessionalProfile
                {
                    UserId = userId,
                    DesiredRole = profileDto.DesiredRole,
                    Skills = profileDto.Skills,
                    Experience = profileDto.Experience,
                    Education = profileDto.Education,
                    AdditionalInformation = profileDto.AdditionalInformation
                };

                profile = await _repository.CreateAsync(profile);
            }
            else
            {
                profile.DesiredRole = profileDto.DesiredRole;
                profile.Skills = profileDto.Skills;
                profile.Experience = profileDto.Experience;
                profile.Education = profileDto.Education;
                profile.AdditionalInformation = profileDto.AdditionalInformation;

                profile = await _repository.UpdateAsync(profile);
            }

            return MapToResponse(profile);
        }

        private ProfessionalProfileResponseDto MapToResponse(ProfessionalProfile profile)
        {
            return new ProfessionalProfileResponseDto
            {
                Id = profile.Id,
                DesiredRole = profile.DesiredRole,
                Skills = profile.Skills,
                Experience = profile.Experience,
                Education = profile.Education,
                AdditionalInformation = profile.AdditionalInformation
            };
        }
    }
}
