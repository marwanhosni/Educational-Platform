using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Exams;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Educational_Platform.Repository.Immplementations;

public class ExamService : IExamService
{
    private readonly AppDbContext _context;

    public ExamService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<object>> CreateExamAsync(CreateExamDto dto)
    {
        var lesson = await _context.Lessons.FindAsync(dto.LessonId);
        if (lesson == null) return ApiResponse<object>.Failure("NOT_FOUND", "الحصة غير موجودة");

        var exam = new LessonExam
        {
            LessonId = dto.LessonId,
            Title = dto.Title,
            Description = dto.Description,
            DurationMinutes = dto.DurationMinutes,
            PassingPercentage = dto.PassingPercentage,
            MaxAttempts = dto.MaxAttempts
        };

        _context.LessonExams.Add(exam);
        await _context.SaveChangesAsync();

        return ApiResponse<object>.SuccessResult(new { ExamId = exam.Id }, "تم إنشاء الامتحان بنجاح");
    }

    public async Task<ApiResponse<object>> AddQuestionAsync(CreateQuestionDto dto)
    {
        var exam = await _context.LessonExams.FindAsync(dto.LessonExamId);
        if (exam == null) return ApiResponse<object>.Failure("NOT_FOUND", "الامتحان غير موجود");

        var question = new ExamQuestion
        {
            LessonExamId = dto.LessonExamId,
            QuestionText = dto.QuestionText,
            QuestionImageUrl = dto.QuestionImageUrl,
            OptionA = dto.OptionA,
            OptionB = dto.OptionB,
            OptionC = dto.OptionC,
            OptionD = dto.OptionD,
            CorrectOption = dto.CorrectOption,
            Points = dto.Points,
            Explanation = dto.Explanation,
            OrderIndex = dto.OrderIndex
        };

        _context.ExamQuestions.Add(question);
        await _context.SaveChangesAsync();

        return ApiResponse<object>.SuccessResult(new { QuestionId = question.Id }, "تمت إضافة السؤال بنجاح");
    }

    public async Task<ApiResponse<ExamTakingDto>> GetExamForTakingAsync(int examId, string studentUserId)
    {
        var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == studentUserId);
        if (student == null) return ApiResponse<ExamTakingDto>.Failure("NOT_FOUND", "الطالب غير موجود");

        var exam = await _context.LessonExams
            .Include(e => e.Questions.OrderBy(q => q.OrderIndex))
            .FirstOrDefaultAsync(e => e.Id == examId);

        if (exam == null) return ApiResponse<ExamTakingDto>.Failure("NOT_FOUND", "الامتحان غير موجود");

        var attemptsCount = await _context.StudentExamSubmissions
            .CountAsync(s => s.StudentProfileId == student.Id && s.LessonExamId == examId);

        if (attemptsCount >= exam.MaxAttempts)
        {
            return ApiResponse<ExamTakingDto>.Failure("MAX_ATTEMPTS_REACHED", $"لقد استنفدت جميع محاولاتك في هذا الامتحان ({exam.MaxAttempts}/{exam.MaxAttempts})");
        }

        var dto = new ExamTakingDto
        {
            ExamId = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            DurationMinutes = exam.DurationMinutes,
            PassingPercentage = exam.PassingPercentage,
            AttemptNumber = attemptsCount + 1,
            MaxAttempts = exam.MaxAttempts,
            Questions = exam.Questions.Select(q => new QuestionTakingDto
            {
                Id = q.Id,
                QuestionText = q.QuestionText,
                QuestionImageUrl = q.QuestionImageUrl,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                Points = q.Points
            }).ToList()
        };

        return ApiResponse<ExamTakingDto>.SuccessResult(dto);
    }

    public async Task<ApiResponse<ExamResultDto>> SubmitExamAsync(SubmitExamDto dto, string studentUserId)
    {
        var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == studentUserId);
        if (student == null) return ApiResponse<ExamResultDto>.Failure("NOT_FOUND", "الطالب غير موجود");

        var exam = await _context.LessonExams.Include(e => e.Questions).FirstOrDefaultAsync(e => e.Id == dto.ExamId);
        if (exam == null) return ApiResponse<ExamResultDto>.Failure("NOT_FOUND", "الامتحان غير موجود");

        var questions = exam.Questions.ToDictionary(q => q.Id);
        int correctCount = 0;
        int totalScore = 0;
        int earnedScore = 0;

        foreach (var q in exam.Questions)
        {
            totalScore += q.Points;
            var studentAns = dto.Answers.FirstOrDefault(a => a.QuestionId == q.Id);
            if (studentAns != null && studentAns.SelectedOption == q.CorrectOption)
            {
                correctCount++;
                earnedScore += q.Points;
            }
        }

        decimal percentage = totalScore > 0 ? Math.Round(((decimal)earnedScore / totalScore) * 100m, 2) : 0m;
        bool isPassed = percentage >= exam.PassingPercentage; 

        var attemptsCount = await _context.StudentExamSubmissions.CountAsync(s => s.StudentProfileId == student.Id && s.LessonExamId == exam.Id);

        var submission = new StudentExamSubmission
        {
            StudentProfileId = student.Id,
            LessonExamId = exam.Id,
            AttemptNumber = attemptsCount + 1,
            TotalQuestions = exam.Questions.Count,
            CorrectAnswersCount = correctCount,
            ScorePercentage = percentage,
            IsPassed = isPassed,
            SubmittedAt = DateTime.UtcNow,
            AnswersJson = JsonSerializer.Serialize(dto.Answers)
        };

        _context.StudentExamSubmissions.Add(submission);

        var currentAccess = await _context.StudentLessonAccesses
             .FirstOrDefaultAsync(a => a.StudentProfileId == student.Id && a.LessonId == exam.LessonId);
        if (currentAccess == null)
        {
            currentAccess = new StudentLessonAccess
            {
                StudentProfileId = student.Id,
                LessonId = exam.LessonId,
                IsUnlocked = true,
                IsExamPassed = isPassed,
                ExamScorePercentage = percentage,
                ViewsUsed = 0
            };
            _context.StudentLessonAccesses.Add(currentAccess);
        }
        else
        {
            if (isPassed) currentAccess.IsExamPassed = true;
            currentAccess.ExamScorePercentage = Math.Max(currentAccess.ExamScorePercentage ?? 0, percentage);
        }

        bool isNextLessonUnlocked = false;
        if (isPassed)
        {
            var nextLessons = await _context.Lessons
                .Where(l => l.PrerequisiteLessonId == exam.LessonId)
                .ToListAsync();

            foreach (var nextL in nextLessons)
            {
                var nextAccess = await _context.StudentLessonAccesses
                    .FirstOrDefaultAsync(a => a.StudentProfileId == student.Id && a.LessonId == nextL.Id);

                if (nextAccess == null)
                {
                    _context.StudentLessonAccesses.Add(new StudentLessonAccess
                    {
                        StudentProfileId = student.Id,
                        LessonId = nextL.Id,
                        IsUnlocked = true,
                        ViewsUsed = 0
                    });
                }
                else
                {
                    nextAccess.IsUnlocked = true;
                }
            }
            isNextLessonUnlocked = true;
        }

        await _context.SaveChangesAsync();

        var message = isPassed
            ? $"ألف مبروك! اجتزت الامتحان بنجاح بنسبة {percentage}% وتم فتح الحصة القادمة لك 🎉"
            : $"حصلت على {percentage}%. يجب الحصول على {exam.PassingPercentage}% على الأقل لفتح الحصة القادمة. يمكنك المحاولة مرة أخرى.";

        var result = new ExamResultDto
        {
            TotalQuestions = exam.Questions.Count,
            CorrectAnswersCount = correctCount,
            ScorePercentage = percentage,
            IsPassed = isPassed,
            IsNextLessonUnlocked = isNextLessonUnlocked,
            Message = message
        };

        return ApiResponse<ExamResultDto>.SuccessResult(result, isPassed ? "تم اجتياز الامتحان بنجاح" : "لم يتم اجتياز الامتحان");
    }
}