
using JobTracker.Backend.Models;

namespace JobTracker.Backend.Interfaces
{
    public interface IJobApplicationRepository
    {
        Task<IEnumerable<JobApplication>> GetAllByUserIdAsync(int userId);
        Task<JobApplication?> GetById(int id, int userId);
        Task<JobApplication> Create(JobApplication jobApplication);
        Task<JobApplication> Update(JobApplication jobApplication);
        Task<bool> Delete(int id, int userId);
    }
}
