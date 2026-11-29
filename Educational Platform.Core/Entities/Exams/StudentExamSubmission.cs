namespace Educational_Platform.Core.Entities;

public class StudentExamSubmission : BaseEntity
{
    public int StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public int LessonExamId { get; set; }
    public LessonExam LessonExam { get; set; } = null!;

    public int AttemptNumber { get; set; } = 1; 

    public int TotalQuestions { get; set; }
    public int CorrectAnswersCount { get; set; }

    public decimal ScorePercentage { get; set; }
    public bool IsPassed { get; set; } 

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public string? AnswersJson { get; set; }
}