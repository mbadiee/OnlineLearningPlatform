namespace OnlineLearning.Domain.Entities;// (پیشرفت یادگیری)

public class LessonProgress
{
    public int Id { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletedAt { get; set; }

    // Foreign Keys
    public int UserId { get; set; }
    public int LessonId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Lesson Lesson { get; set; } = null!;
}