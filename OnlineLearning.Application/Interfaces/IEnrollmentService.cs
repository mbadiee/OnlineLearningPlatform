using OnlineLearning.Application.DTOs.Enrollment;

namespace OnlineLearning.Application.Interfaces;

public interface IEnrollmentService
{
    Task<EnrollmentDto> EnrollAsync(int userId, int courseId);
    Task<List<EnrollmentDto>> GetUserEnrollmentsAsync(int userId);
    Task<bool> IsEnrolledAsync(int userId, int courseId);
}
