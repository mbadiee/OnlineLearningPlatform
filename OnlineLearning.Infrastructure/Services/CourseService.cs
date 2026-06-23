using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Course;
using OnlineLearning.Application.Interfaces;
using OnlineLearning.Domain.Entities;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;

    public CourseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseDto>> GetAllAsync(string? search, string? level)
    {
        var query = _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .Where(c => c.IsPublished)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(c => c.Title.Contains(search));

        if (!string.IsNullOrEmpty(level))
            query = query.Where(c => c.Level == level);

        return await query.Select(c => new CourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Price = c.Price,
            Level = c.Level,
            ThumbnailUrl = c.ThumbnailUrl,
            IsPublished = c.IsPublished,
            InstructorName = c.Instructor.FullName,
            EnrollmentCount = c.Enrollments.Count,
            AverageRating = c.Reviews.Any() ? c.Reviews.Average(r => r.Rating) : 0
        }).ToListAsync();
    }

    public async Task<CourseDto?> GetByIdAsync(int id)
    {
        var c = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (c == null) return null;

        return new CourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Price = c.Price,
            Level = c.Level,
            ThumbnailUrl = c.ThumbnailUrl,
            IsPublished = c.IsPublished,
            InstructorName = c.Instructor.FullName,
            EnrollmentCount = c.Enrollments.Count,
            AverageRating = c.Reviews.Any() ? c.Reviews.Average(r => r.Rating) : 0
        };
    }

    public async Task<CourseDto> CreateAsync(int instructorId, CreateCourseDto dto)
    {
        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            Level = dto.Level,
            ThumbnailUrl = dto.ThumbnailUrl,
            InstructorId = instructorId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(course.Id) ?? throw new Exception("خطا در ذخیره دوره.");
    }

    public async Task<CourseDto?> UpdateAsync(int id, int instructorId, UpdateCourseDto dto)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == instructorId);
        if (course == null) return null;

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Price = dto.Price;
        course.Level = dto.Level;
        course.ThumbnailUrl = dto.ThumbnailUrl;
        course.IsPublished = dto.IsPublished;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id, int instructorId)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == instructorId);
        if (course == null) return false;

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return true;
    }
}
