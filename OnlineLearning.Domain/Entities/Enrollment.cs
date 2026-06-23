namespace OnlineLearning.Domain.Entities;//(ثبت‌نام در دوره)

public class Enrollment
{
    public int Id { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public bool IsCompleted { get; set; } = false;

    // Foreign Keys
    public int UserId { get; set; }
    public int CourseId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}