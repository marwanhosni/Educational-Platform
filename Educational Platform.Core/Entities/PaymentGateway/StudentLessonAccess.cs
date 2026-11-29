namespace Educational_Platform.Core.Entities;

public class StudentLessonAccess : BaseEntity
{
    public int StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public int? CourseEnrollmentId { get; set; } 
    public CourseEnrollment? CourseEnrollment { get; set; }

    public bool IsUnlocked { get; set; } = true; 

    public int ViewsUsed { get; set; } = 0; 
    public DateTime? LastViewedAt { get; set; } 

    public bool IsExamPassed { get; set; } = false; 
    public decimal? ExamScorePercentage { get; set; } 
}