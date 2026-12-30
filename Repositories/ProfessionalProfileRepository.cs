
using JobTracker.Backend.Data;
using JobTracker.Backend.Interfaces;
using JobTracker.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Backend.Repositories
{
    public class ProfessionalProfileRepository : IProfessionalProfileRepository
    {
        private readonly AppDbContext _context;

        public ProfessionalProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProfessionalProfile?> GetByUserIdAsync(int userId)
        {
            return await _context.ProfessionalProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<ProfessionalProfile> CreateAsync(ProfessionalProfile profile)
        {
            await _context.ProfessionalProfiles.AddAsync(profile);

            await _context.SaveChangesAsync();

            return profile;
        }

        public async Task<ProfessionalProfile> UpdateAsync(ProfessionalProfile profile)
        {
            _context.ProfessionalProfiles.Update(profile);

            await _context.SaveChangesAsync();

            return profile;
        }
    }
}
