using MediatR;
using OnlineLearning.Application.DTOs.Course;

namespace OnlineLearning.Application.Features.Courses.Commands.UpdateCourse;

public record UpdateCourseCommand(
    int Id,
    int InstructorId,
    string Title,
    string Description,
    decimal Price,
    string Level,
    bool IsPublished,
    string? ThumbnailUrl
) : IRequest<CourseDto?>;
