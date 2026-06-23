using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Enrollment;
using OnlineLearning.Application.Features.Enrollments.Queries.GetUserEnrollments;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Enrollments.Queries.GetUserEnrollments;

public class GetUserEnrollmentsHandler : IRequestHandler<GetUserEnrollmentsQuery, List<EnrollmentDto>>
{
    private readonly AppDbContext _context;

    public GetUserEnrollmentsHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EnrollmentDto>> Handle(GetUserEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Include(e => e.User)
            .Include(e => e.Course)
            .Where(e => e.UserId == request.UserId)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                UserId = e.UserId,
                UserName = e.User != null ? e.User.FullName : "",
                CourseId = e.CourseId,
                CourseTitle = e.Course != null ? e.Course.Title : "",
                EnrolledAt = e.EnrolledAt,
                IsCompleted = e.IsCompleted
            })
            .ToListAsync(cancellationToken);
    }
}
