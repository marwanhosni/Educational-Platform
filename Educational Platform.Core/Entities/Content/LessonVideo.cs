using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Entities;

public class LessonVideo : BaseEntity
{
    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty; 
    public VideoProvider Provider { get; set; } = VideoProvider.YouTubeUnlisted;
    public int DurationMinutes { get; set; } = 0;
    public int OrderIndex { get; set; } = 1;
}