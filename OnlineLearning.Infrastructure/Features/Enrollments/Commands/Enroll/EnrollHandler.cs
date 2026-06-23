using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Enrollment;
using OnlineLearning.Application.Features.Enrollments.Commands.Enroll;
using OnlineLearning.Domain.Entities;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Enrollments.Commands.Enroll;

public class EnrollHandler : IRequestHandler<EnrollCommand, EnrollmentDto>
{
    private readonly AppDbContext _context;

    public EnrollHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentDto> Handle(EnrollCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FindAsync(new object[] { request.UserId }, cancellationToken);
        if (user == null)
            throw new Exception("کاربر یافت نشد.");

        var course = await _context.Courses.FindAsync(new object[] { request.CourseId }, cancellationToken);
        if (course == null || !course.IsPublished)
            throw new Exception("دوره یافت نشد یا منتشر نشده است.");

        var alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e => e.UserId == request.UserId && e.CourseId == request.CourseId, cancellationToken);
        if (alreadyEnrolled)
            throw new Exception("قبلاً در این دوره ثبت‌نام کرده‌اید.");

        var enrollment = new Enrollment
        {
            UserId = request.UserId,
            CourseId = request.CourseId,
            EnrolledAt = DateTime.UtcNow,
            IsCompleted = false
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync(cancellationToken);

        return new EnrollmentDto
        {
            Id = enrollment.Id,
            UserId = enrollment.UserId,
            UserName = user.FullName,
            CourseId = enrollment.CourseId,
            CourseTitle = course.Title,
            EnrolledAt = enrollment.EnrolledAt,
            IsCompleted = enrollment.IsCompleted
        };
    }
}
