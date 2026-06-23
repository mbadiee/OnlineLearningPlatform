namespace OnlineLearning.Domain.Entities;//جلسه

public class Lesson
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public int Order { get; set; }
    public bool IsFreePreview { get; set; } = false;

    // Foreign Key
    public int SectionId { get; set; }

    // Navigation Properties
    public Section Section { get; set; } = null!;
    public ICollection<LessonProgress> Progresses { get; set; } = new List<LessonProgress>();
}