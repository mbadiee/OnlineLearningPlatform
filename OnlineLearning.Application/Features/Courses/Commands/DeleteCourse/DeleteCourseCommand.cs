using MediatR;

namespace OnlineLearning.Application.Features.Courses.Commands.DeleteCourse;

// Command برای حذف — نتیجه bool است: موفق یا ناموفق
public record DeleteCourseCommand(int Id, int InstructorId) : IRequest<bool>;
