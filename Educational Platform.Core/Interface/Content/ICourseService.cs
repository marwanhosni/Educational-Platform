using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Content;
using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Interface;

public interface ICourseService
{
    // For Admin
    Task<ApiResponse<CourseResponseDto>> CreateCourseAsync(CreateCourseDto dto);
    Task<ApiResponse<ChapterDto>> CreateChapterAsync(CreateChapterDto dto);
    Task<ApiResponse<LessonDto>> CreateLessonAsync(CreateLessonDto dto);
    Task<ApiResponse<VideoDto>> AddVideoToLessonAsync(CreateVideoDto dto);
    Task<ApiResponse<AttachmentDto>> AddAttachmentToLessonAsync(int lessonId, string title, Stream fileStream, string fileName);

    // For Student And Guest
    Task<ApiResponse<List<CourseResponseDto>>> GetCoursesAsync(Grade? grade, string? studentUserId);
    Task<ApiResponse<List<ChapterDto>>> GetCourseSyllabusAsync(int courseId, string? studentUserId);
    Task<ApiResponse<LessonDto>> WatchLessonAsync(int lessonId, string studentUserId); 
}