using MediatR;
using OnlineLearning.Application.DTOs.Enrollment;

namespace OnlineLearning.Application.Features.Enrollments.Commands.Enroll;

public record EnrollCommand(int UserId, int CourseId) : IRequest<EnrollmentDto>;
