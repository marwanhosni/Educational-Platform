using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Dtos.Payments;

public class UnpaidStudentDto
{
    public int StudentProfileId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentPhone { get; set; } = string.Empty;
    public string ParentPhone { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public Grade Grade { get; set; }
    public string GradeArabic { get; set; } = string.Empty;
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal ExpectedAmount { get; set; } 
    public string WhatsAppDirectLink { get; set; } = string.Empty; 
}