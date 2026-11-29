using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Dtos.Student;

public class StudentMyGroupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Grade Grade { get; set; }
    public string GradeArabic { get; set; } = string.Empty;
    public GroupType GroupType { get; set; }
    public DayOfWeek? DayOfWeek { get; set; }
    public string? DayOfWeekArabic { get; set; }
    public TimeOnly? StartTime { get; set; }
}