namespace OnlineLearning.Application.DTOs.Enrollment;

public class EnrollmentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
    public bool IsCompleted { get; set; }
}
