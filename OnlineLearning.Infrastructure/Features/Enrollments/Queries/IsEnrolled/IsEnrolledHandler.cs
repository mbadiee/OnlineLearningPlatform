using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.Features.Enrollments.Queries.IsEnrolled;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Enrollments.Queries.IsEnrolled;

public class IsEnrolledHandler : IRequestHandler<IsEnrolledQuery, bool>
{
    private readonly AppDbContext _context;

    public IsEnrolledHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(IsEnrolledQuery request, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .AnyAsync(e => e.UserId == request.UserId && e.CourseId == request.CourseId, cancellationToken);
    }
}
