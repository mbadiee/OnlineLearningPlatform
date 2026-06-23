using OnlineLearning.Application.DTOs.Course;

namespace OnlineLearning.Application.Interfaces;

public interface ICourseService
{
    Task<List<CourseDto>> GetAllAsync(string? search, string? level);
    Task<CourseDto?> GetByIdAsync(int id);
    Task<CourseDto> CreateAsync(int instructorId, CreateCourseDto dto);
    Task<CourseDto?> UpdateAsync(int id, int instructorId, UpdateCourseDto dto);
    Task<bool> DeleteAsync(int id, int instructorId);
}