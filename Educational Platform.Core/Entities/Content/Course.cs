using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public Grade Grade { get; set; }
    public int Term { get; set; } = 1; 

    public decimal FullTermPrice { get; set; }

    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; } = true; 

    public ICollection<Chapter> Chapters { get; set; } = new List<Chapter>();
}