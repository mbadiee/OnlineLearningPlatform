using MediatR;
using OnlineLearning.Application.DTOs.Course;

namespace OnlineLearning.Application.Features.Courses.Queries.GetCourseById;

// Query با یک Id: "دوره شماره X را بده"
// اگر پیدا نشد null برمی‌گرداند
public record GetCourseByIdQuery(int Id) : IRequest<CourseDto?>;
