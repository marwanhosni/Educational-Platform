namespace Educational_Platform.Core.Entities;

public class CourseEnrollment : BaseEntity
{
    public int StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public decimal PricePaid { get; set; } 

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}