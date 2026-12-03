using JobTracker.Backend.Data;
using JobTracker.Backend.Interfaces;
using JobTracker.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Backend.Repositories
{
    public class JobApplicationRepository : IJobApplicationRepository
    {
        private readonly AppDbContext _context;

        public JobApplicationRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<JobApplication> Create(JobApplication jobApplication)
        {
            await _context.JobApplications.AddAsync(jobApplication);
            await _context.SaveChangesAsync();

            return jobApplication;
        }

        public async Task<bool> Delete(int id)
        {
            var jobApplication = await _context.JobApplications.FirstOrDefaultAsync(x => x.Id == id);

            if (jobApplication == null)
            {
                return false;
            }
            _context.JobApplications.Remove(jobApplication);
            await _context.SaveChangesAsync();
            return true;
        }

        

        public async Task<List<JobApplication>> GetAllAsync()
        {
            return await _context.JobApplications.ToListAsync();
        }

        public async Task<IEnumerable<JobApplication>> GetAllByUserIdAsync(int userId)
        {
            return await _context.JobApplications.Where(x => x.UserId == userId).ToListAsync();
        }

        public async Task<JobApplication?> GetById(int id)
        {
            return await _context.JobApplications.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<JobApplication> Update(JobApplication jobApplication)
        {
            _context.JobApplications.Update(jobApplication);
            await _context.SaveChangesAsync();
            return jobApplication;
        }
    }
}
