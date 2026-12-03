using JobTracker.Backend.DTOs;
using JobTracker.Backend.Interfaces;
using JobTracker.Backend.Models;

namespace JobTracker.Backend.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;

        public JobApplicationService(IJobApplicationRepository jobApplicationRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
        }

        private void ValidateFeedback(CreateJobApplicationDto createJobApplicationDto)
        {
            if (createJobApplicationDto.HasFeedback && string.IsNullOrWhiteSpace(createJobApplicationDto.FeedbackDescription))
            {
                throw new Exception("Feedback is required!");
            }

            if (!createJobApplicationDto.HasFeedback)
            {
                createJobApplicationDto.FeedbackDescription = string.Empty;
            }
        }

        public async Task<JobApplicationResponseDto> CreateJobApplication(int userId, CreateJobApplicationDto createJobApplicationDto)
        {
            ValidateFeedback(createJobApplicationDto);

            var jobApplication = new JobApplication
            {
                UserId = userId,
                Enterprise = createJobApplicationDto.Enterprise,
                Position = createJobApplicationDto.Position,
                PositionDescription = createJobApplicationDto.PositionDescription,
                Status = createJobApplicationDto.Status,
                Network = createJobApplicationDto.Network,
                HasFeedback = createJobApplicationDto.HasFeedback,
                FeedbackDescription = createJobApplicationDto.FeedbackDescription,
                ApplicationDate = createJobApplicationDto.ApplicationDate
            };

            var createdApplication = await _jobApplicationRepository.Create(jobApplication);

            return MapToResponse(createdApplication);
        }

        public async Task<List<JobApplicationResponseDto>> GetAllAsync(int userId)
        {
            var applications = await _jobApplicationRepository.GetAllByUserIdAsync(userId);

            return applications.Select(MapToResponse).ToList();
        }

        public async Task<JobApplicationResponseDto?> GetJobApplicationById(int id, int userId)
        {
            var jobApplication = await _jobApplicationRepository.GetById(id);

            if (jobApplication == null || jobApplication.UserId != userId)
            {
                throw new Exception("Application not found.");
            }

            return MapToResponse(jobApplication);
        }

        public async Task<JobApplicationResponseDto?> UpdateJobApplication(int id, int userId, CreateJobApplicationDto createJobApplicationDto)
        {
            ValidateFeedback(createJobApplicationDto);

            var jobApplication = await _jobApplicationRepository.GetById(id);

            if (jobApplication == null || jobApplication.UserId != userId)
            {
                throw new Exception("Application not found.");
            }

            jobApplication.Enterprise = createJobApplicationDto.Enterprise;
            jobApplication.Position = createJobApplicationDto.Position;
            jobApplication.PositionDescription = createJobApplicationDto.PositionDescription;
            jobApplication.Status = createJobApplicationDto.Status;
            jobApplication.Network = createJobApplicationDto.Network;
            jobApplication.HasFeedback = createJobApplicationDto.HasFeedback;
            jobApplication.FeedbackDescription = createJobApplicationDto.FeedbackDescription;
            jobApplication.ApplicationDate = createJobApplicationDto.ApplicationDate;

            var updatedApplication = await _jobApplicationRepository.Update(jobApplication);

            return MapToResponse(updatedApplication);
        }

        public async Task DeleteJobApplication(int id, int userId)
        {
            var jobApplication = await _jobApplicationRepository.GetById(id);

            if (jobApplication == null || jobApplication.UserId != userId)
            {
                throw new Exception("Application not found.");
            }

            await _jobApplicationRepository.Delete(id);
        }

        private JobApplicationResponseDto MapToResponse(JobApplication application)
        {
            return new JobApplicationResponseDto
            {
                Id = application.Id,
                UserId = application.UserId,
                Enterprise = application.Enterprise,
                Position = application.Position,
                PositionDescription = application.PositionDescription,
                Status = application.Status,
                Network = application.Network,
                HasFeedback = application.HasFeedback,
                FeedbackDescription = application.FeedbackDescription,
                ApplicationDate = application.ApplicationDate
            };
        }
    }
}