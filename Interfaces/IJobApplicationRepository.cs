using JobTracker.Backend.Models;

namespace JobTracker.Backend.Interfaces
{
    public interface IJobApplicationRepository
    {
        Task<List<JobApplication>> GetAllAsync();
        Task<IEnumerable<JobApplication>> GetAllByUserIdAsync(int userId);
        Task<JobApplication?> GetById(int id);
        Task<JobApplication> Create(JobApplication jobApplication);
        Task<JobApplication> Update(JobApplication jobApplication);
        Task<bool> Delete(int id);
    }
}
