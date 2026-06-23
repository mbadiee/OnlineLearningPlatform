using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Course;
using OnlineLearning.Application.Features.Courses.Queries.GetAllCourses;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Courses.Queries.GetAllCourses;

public class GetAllCoursesHandler : IRequestHandler<GetAllCoursesQuery, List<CourseDto>>
{
    private readonly AppDbContext _context;

    public GetAllCoursesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseDto>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .Where(c => c.IsPublished)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.Search))
            query = query.Where(c => c.Title.Contains(request.Search) ||
                                     c.Description.Contains(request.Search));

        if (!string.IsNullOrEmpty(request.Level))
            query = query.Where(c => c.Level == request.Level);

        return await query.Select(c => new CourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Price = c.Price,
            Level = c.Level,
            IsPublished = c.IsPublished,
            ThumbnailUrl = c.ThumbnailUrl,
            InstructorId = c.InstructorId,
            InstructorName = c.Instructor != null ? c.Instructor.FullName : "",
            EnrollmentCount = c.Enrollments.Count,
            AverageRating = c.Reviews.Any() ? c.Reviews.Average(r => r.Rating) : 0
        }).ToListAsync(cancellationToken);
    }
}
