using JobTracker.Backend.DTOs;

namespace JobTracker.Backend.Interfaces
{
    public interface IJobApplicationService
    {
        Task<JobApplicationResponseDto> CreateJobApplication(int userId, CreateJobApplicationDto createJobApplicationDto);
        Task<List<JobApplicationResponseDto>> GetAllAsync(int userId);
        Task<JobApplicationResponseDto?> GetJobApplicationById(int id, int userId);
        Task<JobApplicationResponseDto?> UpdateJobApplication(int id, int userId, CreateJobApplicationDto createJobApplicationDto);
        Task DeleteJobApplication(int id, int userId);
    }
}