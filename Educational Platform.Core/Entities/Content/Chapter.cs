namespace Educational_Platform.Core.Entities;

public class Chapter : BaseEntity
{
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public int OrderIndex { get; set; } = 1; 

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}