
using JobTracker.Backend.DTOs.Profile;

namespace JobTracker.Backend.Interfaces
{
    public interface IProfessionalProfileService
    {
        Task<ProfessionalProfileResponseDto?> GetByUserIdAsync(int userId);

        Task<ProfessionalProfileResponseDto> CreateOrUpdateAsync(
            int userId,
            CreateOrUpdateProfileDto profileDto);
    }
}
