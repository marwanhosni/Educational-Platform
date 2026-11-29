using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Exams;

namespace Educational_Platform.Core.Interface;

public interface IExamService
{
    Task<ApiResponse<object>> CreateExamAsync(CreateExamDto dto);
    Task<ApiResponse<object>> AddQuestionAsync(CreateQuestionDto dto);

    Task<ApiResponse<ExamTakingDto>> GetExamForTakingAsync(int examId, string studentUserId);
    Task<ApiResponse<ExamResultDto>> SubmitExamAsync(SubmitExamDto dto, string studentUserId); // التصحيح اللحظي وفك القفل
}