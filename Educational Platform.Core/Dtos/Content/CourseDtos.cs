using Educational_Platform.Core.EnumGrade;
using System.ComponentModel.DataAnnotations;

namespace Educational_Platform.Core.Dtos.Content;

public class CreateCourseDto
{
    [Required(ErrorMessage = "عنوان الكورس مطلوب")]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Grade Grade { get; set; }
    public int Term { get; set; } = 1;
    public decimal FullTermPrice { get; set; }
    public string? CoverImageUrl { get; set; }
}

public class CourseResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Grade Grade { get; set; }
    public string GradeArabic { get; set; } = string.Empty;
    public int Term { get; set; }
    public decimal FullTermPrice { get; set; }
    public string? CoverImageUrl { get; set; }
    public int ChaptersCount { get; set; }
    public int LessonsCount { get; set; }
    public bool IsEnrolled { get; set; } 
}

public class CreateChapterDto
{
    public int CourseId { get; set; }
    [Required(ErrorMessage = "عنوان الوحدة مطلوب")]
    public string Title { get; set; } = string.Empty;
    public int OrderIndex { get; set; } = 1;
}

public class ChapterDto
{
    public int Id { get; set; }
    public int CourseId { get; set; } 
    public string Title { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public List<LessonDto> Lessons { get; set; } = new();
}

public class CreateLessonDto
{
    public int ChapterId { get; set; }
    [Required(ErrorMessage = "عنوان الدرس مطلوب")]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrderIndex { get; set; } = 1;
    public decimal Price { get; set; }
    public bool IsFreePreview { get; set; } = false;
    public int MaxViews { get; set; } = 3;
    public int? PrerequisiteLessonId { get; set; } 
    public decimal MinPassingPercentage { get; set; } = 60m;
}

public class LessonDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrderIndex { get; set; }
    public decimal Price { get; set; }
    public bool IsFreePreview { get; set; }
    public int MaxViews { get; set; }

    public bool IsUnlocked { get; set; } 
    public string? LockReason { get; set; }
    public int ViewsUsed { get; set; } 
    public int ViewsRemaining => Math.Max(0, MaxViews - ViewsUsed); 

    public List<VideoDto> Videos { get; set; } = new();
    public List<AttachmentDto> Attachments { get; set; } = new();
    public bool HasExam { get; set; }
    public int? ExamId { get; set; }
}

public class CreateVideoDto
{
    public int LessonId { get; set; }
    [Required] public string Title { get; set; } = string.Empty;
    [Required] public string VideoUrl { get; set; } = string.Empty;
    public VideoProvider Provider { get; set; } = VideoProvider.YouTubeUnlisted;
    public int DurationMinutes { get; set; }
    public int OrderIndex { get; set; } = 1;
}

public class VideoDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public VideoProvider Provider { get; set; }
    public int DurationMinutes { get; set; }
}

public class AttachmentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileExtension { get; set; } = ".pdf";
    public long FileSizeBytes { get; set; }
}