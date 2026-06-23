using MediatR;
using OnlineLearning.Application.DTOs.Course;

namespace OnlineLearning.Application.Features.Courses.Commands.CreateCourse;

// Command = دستوری که می‌دهیم: "یک دوره جدید بساز"
// InstructorId از Token می‌آید (در Controller ست می‌شود)
public record CreateCourseCommand(
    int InstructorId,
    string Title,
    string Description,
    decimal Price,
    string Level,
    string? ThumbnailUrl
) : IRequest<CourseDto>;
