namespace Educational_Platform.Core.Entities;

public class AttendanceSession : BaseEntity
{
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public DateOnly SessionDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public string Title { get; set; } = string.Empty; 
    public string? CreatedById { get; set; } 

    public ICollection<AttendanceRecord> Records { get; set; } = new List<AttendanceRecord>();
}