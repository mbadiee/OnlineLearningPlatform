namespace OnlineLearning.Domain.Entities;//(نظر و امتیاز)

public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; } // 1 تا 5
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    public int UserId { get; set; }
    public int CourseId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}