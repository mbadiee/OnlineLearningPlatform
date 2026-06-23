using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Course;
using OnlineLearning.Application.Features.Courses.Commands.UpdateCourse;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Courses.Commands.UpdateCourse;

public class UpdateCourseHandler : IRequestHandler<UpdateCourseCommand, CourseDto?>
{
    private readonly AppDbContext _context;

    public UpdateCourseHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CourseDto?> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .Include(c => c.Instructor)
            .FirstOrDefaultAsync(c => c.Id == request.Id && c.InstructorId == request.InstructorId, cancellationToken);

        if (course == null) return null;

        course.Title = request.Title;
        course.Description = request.Description;
        course.Price = request.Price;
        course.Level = request.Level;
        course.IsPublished = request.IsPublished;
        course.ThumbnailUrl = request.ThumbnailUrl;

        await _context.SaveChangesAsync(cancellationToken);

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
            EnrollmentCount = 0,
            AverageRating = 0
        };
    }
}
