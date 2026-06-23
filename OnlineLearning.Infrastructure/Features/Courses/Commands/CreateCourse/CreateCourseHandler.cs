using MediatR;
using OnlineLearning.Application.DTOs.Course;
using OnlineLearning.Application.Features.Courses.Commands.CreateCourse;
using OnlineLearning.Domain.Entities;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Courses.Commands.CreateCourse;

public class CreateCourseHandler : IRequestHandler<CreateCourseCommand, CourseDto>
{
    private readonly AppDbContext _context;

    public CreateCourseHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CourseDto> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = new Course
        {
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            Level = request.Level,
            ThumbnailUrl = request.ThumbnailUrl,
            InstructorId = request.InstructorId,
            IsPublished = false
        };

        _context.Courses.Add(course);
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
            InstructorName = "",
            EnrollmentCount = 0,
            AverageRating = 0
        };
    }
}
