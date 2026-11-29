using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Dtos.Student;

public class StudentProfileResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string StudentTypeArabic { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string ParentPhone { get; set; } = string.Empty;
    public string? StudentCode { get; set; }
    public Grade Grade { get; set; }
    public string GradeArabic { get; set; } = string.Empty;
    public StudentType StudentType { get; set; }
    public StudentStatus Status { get; set; }
    public int? GroupId { get; set; }
    public string? GroupName { get; set; }
    public DateTime CreatedAt { get; set; }
}