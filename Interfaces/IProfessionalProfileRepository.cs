
using JobTracker.Backend.Models;

namespace JobTracker.Backend.Interfaces
{
    public interface IProfessionalProfileRepository
    {
        Task<ProfessionalProfile?> GetByUserIdAsync(int userId);

        Task<ProfessionalProfile> CreateAsync(ProfessionalProfile profile);

        Task<ProfessionalProfile> UpdateAsync(ProfessionalProfile profile);
    }
}
