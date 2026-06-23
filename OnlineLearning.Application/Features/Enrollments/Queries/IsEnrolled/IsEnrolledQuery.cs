using MediatR;

namespace OnlineLearning.Application.Features.Enrollments.Queries.IsEnrolled;

public record IsEnrolledQuery(int UserId, int CourseId) : IRequest<bool>;
