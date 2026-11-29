namespace Educational_Platform.Core.Entities;

public class LessonAttachment : BaseEntity
{
    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public string Title { get; set; } = string.Empty; 
    public string FileUrl { get; set; } = string.Empty; 
    public string FileExtension { get; set; } = ".pdf";
    public long FileSizeBytes { get; set; }
}