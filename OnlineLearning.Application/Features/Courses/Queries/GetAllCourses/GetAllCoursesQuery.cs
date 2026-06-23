using MediatR;
using OnlineLearning.Application.DTOs.Course;

namespace OnlineLearning.Application.Features.Courses.Queries.GetAllCourses;

// Query = سوالی که می‌پرسیم: "همه دوره‌ها را بده"
// IRequest<T> = این Query یک لیست CourseDto برمی‌گرداند
public record GetAllCoursesQuery(string? Search, string? Level)
    : IRequest<List<CourseDto>>;
