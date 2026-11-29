using Educational_Platform.Core.EnumGrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Groups;

public class GroupResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Grade Grade { get; set; }
    public GroupType GroupType { get; set; }
    public DayOfWeek? DayOfWeek { get; set; }
    public TimeOnly? StartTime { get; set; }
    public int Capacity { get; set; }
    public int CurrentStudentsCount { get; set; } // عدد الطلاب المسكنين فيها حالياً
    public bool IsActive { get; set; }
    public bool IsFull => CurrentStudentsCount >= Capacity;
}