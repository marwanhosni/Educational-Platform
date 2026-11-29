using Educational_Platform.Core.EnumGrade;
using System.ComponentModel.DataAnnotations;

namespace Educational_Platform.Core.Dtos.Exams;

public class CreateExamDto
{
    public int LessonId { get; set; }
    [Required] public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; } = 20;
    public decimal PassingPercentage { get; set; } = 60m;
    public int MaxAttempts { get; set; } = 2;
}

public class CreateQuestionDto
{
    public int LessonExamId { get; set; }
    [Required] public string QuestionText { get; set; } = string.Empty;
    public string? QuestionImageUrl { get; set; }
    [Required] public string OptionA { get; set; } = string.Empty;
    [Required] public string OptionB { get; set; } = string.Empty;
    [Required] public string OptionC { get; set; } = string.Empty;
    [Required] public string OptionD { get; set; } = string.Empty;
    public QuestionOption CorrectOption { get; set; }
    public int Points { get; set; } = 1;
    public string? Explanation { get; set; }
    public int OrderIndex { get; set; } = 1;
}

public class ExamTakingDto
{
    public int ExamId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public decimal PassingPercentage { get; set; }
    public int AttemptNumber { get; set; }
    public int MaxAttempts { get; set; }
    public List<QuestionTakingDto> Questions { get; set; } = new();
}

public class QuestionTakingDto
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionImageUrl { get; set; }
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public int Points { get; set; }
}

public class SubmitExamDto
{
    public int ExamId { get; set; }
    public List<QuestionAnswerDto> Answers { get; set; } = new();
}

public class QuestionAnswerDto
{
    public int QuestionId { get; set; }
    public QuestionOption SelectedOption { get; set; }
}

public class ExamResultDto
{
    public int TotalQuestions { get; set; }
    public int CorrectAnswersCount { get; set; }
    public decimal ScorePercentage { get; set; }
    public bool IsPassed { get; set; } 
    public bool IsNextLessonUnlocked { get; set; } 
    public string Message { get; set; } = string.Empty;
}