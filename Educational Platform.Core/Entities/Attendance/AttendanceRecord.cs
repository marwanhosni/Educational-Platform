using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Entities;

public class AttendanceRecord : BaseEntity
{
    public int AttendanceSessionId { get; set; }
    public AttendanceSession AttendanceSession { get; set; } = null!;

    public int StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent; 
    public DateTime? AttendedAt { get; set; }
    public string? ScannedById { get; set; }
    public string? Notes { get; set; } 
    public bool IsPaymentWarningShown { get; set; } = false; 
}