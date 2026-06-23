using MediatR;
using OnlineLearning.Application.DTOs.Enrollment;

namespace OnlineLearning.Application.Features.Enrollments.Queries.GetUserEnrollments;

public record GetUserEnrollmentsQuery(int UserId) : IRequest<List<EnrollmentDto>>;
