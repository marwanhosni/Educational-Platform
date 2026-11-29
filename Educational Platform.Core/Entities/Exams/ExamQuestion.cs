using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Entities;

public class ExamQuestion : BaseEntity
{
    public int LessonExamId { get; set; }
    public LessonExam LessonExam { get; set; } = null!;

    public string QuestionText { get; set; } = string.Empty; 
    public string? QuestionImageUrl { get; set; } 

    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;

    public QuestionOption CorrectOption { get; set; } 
    public int Points { get; set; } = 1; 

    public string? Explanation { get; set; }
    public int OrderIndex { get; set; } = 1;
}