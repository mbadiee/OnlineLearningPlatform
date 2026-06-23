using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Course;
using OnlineLearning.Application.Features.Courses.Queries.GetCourseById;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Courses.Queries.GetCourseById;

public class GetCourseByIdHandler : IRequestHandler<GetCourseByIdQuery, CourseDto?>
{
    private readonly AppDbContext _context;

    public GetCourseByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CourseDto?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (course == null) return null;

        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Price = course.Price,
            Level = course.Level,
            IsPublished = course.IsPublished,
            ThumbnailUrl = course.ThumbnailUrl,
            InstructorId = course.InstructorId,
            InstructorName = course.Instructor?.FullName ?? "",
            EnrollmentCount = course.Enrollments.Count,
            AverageRating = course.Reviews.Any() ? course.Reviews.Average(r => r.Rating) : 0
        };
    }
}
