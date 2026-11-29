namespace Educational_Platform.Core.Entities;

public class Lesson : BaseEntity
{
    public int ChapterId { get; set; }
    public Chapter Chapter { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrderIndex { get; set; } = 1; 

    public decimal Price { get; set; } 
    public bool IsFreePreview { get; set; } = false; 

    public int MaxViews { get; set; } = 3; 

    public int? PrerequisiteLessonId { get; set; } 
    public Lesson? PrerequisiteLesson { get; set; }
    public decimal MinPassingPercentage { get; set; } = 60m; 

    public bool IsPublished { get; set; } = true;

    public ICollection<LessonVideo> Videos { get; set; } = new List<LessonVideo>();
    public ICollection<LessonAttachment> Attachments { get; set; } = new List<LessonAttachment>();
}