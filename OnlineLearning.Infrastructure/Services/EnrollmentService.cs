using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Enrollment;
using OnlineLearning.Application.Interfaces;
using OnlineLearning.Domain.Entities;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly AppDbContext _context;

    public EnrollmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentDto> EnrollAsync(int userId, int courseId)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            throw new Exception("کاربر یافت نشد.");

        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.IsPublished);
        if (course == null)
            throw new Exception("دوره یافت نشد یا منتشر نشده است.");

        var alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);
        if (alreadyEnrolled)
            throw new Exception("قبلاً در این دوره ثبت‌نام کرده‌اید.");

        var enrollment = new Enrollment
        {
            UserId = userId,
            CourseId = courseId
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        return await GetEnrollmentDto(enrollment.Id);
    }

    public async Task<List<EnrollmentDto>> GetUserEnrollmentsAsync(int userId)
    {
        return await _context.Enrollments
            .Include(e => e.User)
            .Include(e => e.Course)
            .Where(e => e.UserId == userId)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                UserId = e.UserId,
                UserName = e.User.FullName,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                EnrolledAt = e.EnrolledAt,
                IsCompleted = e.IsCompleted
            })
            .ToListAsync();
    }

    public async Task<bool> IsEnrolledAsync(int userId, int courseId)
    {
        return await _context.Enrollments
            .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);
    }

    private async Task<EnrollmentDto> GetEnrollmentDto(int enrollmentId)
    {
        var e = await _context.Enrollments
            .Include(e => e.User)
            .Include(e => e.Course)
            .FirstAsync(e => e.Id == enrollmentId);

        return new EnrollmentDto
        {
            Id = e.Id,
            UserId = e.UserId,
            UserName = e.User.FullName,
            CourseId = e.CourseId,
            CourseTitle = e.Course.Title,
            EnrolledAt = e.EnrolledAt,
            IsCompleted = e.IsCompleted
        };
    }
}
