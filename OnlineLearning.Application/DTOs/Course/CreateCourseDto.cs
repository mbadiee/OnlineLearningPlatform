namespace OnlineLearning.Application.DTOs.Course;

public class CreateCourseDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Level { get; set; } = "Beginner";
    public string ThumbnailUrl { get; set; } = string.Empty;
}