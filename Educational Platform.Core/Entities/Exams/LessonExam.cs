namespace Educational_Platform.Core.Entities;

public class LessonExam : BaseEntity
{
    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public string Title { get; set; } = string.Empty; 
    public string? Description { get; set; }

    public int DurationMinutes { get; set; } = 20;
    public decimal PassingPercentage { get; set; } = 60m; 
    public int MaxAttempts { get; set; } = 2;

    public bool IsRequiredToUnlockNextLesson { get; set; } = true; 
    public bool IsPublished { get; set; } = true;

    public ICollection<ExamQuestion> Questions { get; set; } = new List<ExamQuestion>();
    public ICollection<StudentExamSubmission> Submissions { get; set; } = new List<StudentExamSubmission>();
}