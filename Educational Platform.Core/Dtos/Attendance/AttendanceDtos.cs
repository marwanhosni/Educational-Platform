using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Dtos.Attendance;

public class CreateAttendanceSessionDto
{
    public int GroupId { get; set; }
    public DateOnly SessionDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public string Title { get; set; } = string.Empty; 
}

public class AttendanceSessionResponseDto
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string GradeArabic { get; set; } = string.Empty;
    public DateOnly SessionDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int LateCount { get; set; }
    public int ExcusedCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ScanBarcodeDto
{
    public string StudentCode { get; set; } = string.Empty;
    public int? SessionId { get; set; }

    public class ScanBarcodeResultDto
    {
        public int StudentProfileId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public AttendanceStatus Status { get; set; }
        public DateTime AttendedAt { get; set; }
        public bool HasPaidCurrentMonth { get; set; }
        public string PaymentStatusMessage { get; set; } = string.Empty;
        public string ParentPhone { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class UpdateStudentAttendanceDto
    {
        public int StudentProfileId { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Notes { get; set; }
    }

    public class BulkAttendanceUpdateDto
    {
        public int SessionId { get; set; }
        public List<UpdateStudentAttendanceDto> Records { get; set; } = new();
    }

    public class SessionStudentAttendanceDto
    {
        public int StudentProfileId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ParentPhone { get; set; } = string.Empty;
        public AttendanceStatus Status { get; set; }
        public DateTime? AttendedAt { get; set; }
        public string? Notes { get; set; }
        public bool HasPaidCurrentMonth { get; set; }
    }

    public class SessionSheetResponseDto
    {
        public int SessionId { get; set; }
        public string SessionTitle { get; set; } = string.Empty;
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public DateOnly SessionDate { get; set; }
        public int TotalStudents { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public List<SessionStudentAttendanceDto> Students { get; set; } = new();
    }

    public class AbsentStudentReportDto
    {
        public int StudentProfileId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public string ParentPhone { get; set; } = string.Empty;
        public string WhatsAppReminderUrl { get; set; } = string.Empty;
        public string SessionTitle { get; set; } = string.Empty;
        public DateOnly SessionDate { get; set; }
    }
}