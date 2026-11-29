using Educational_Platform.Core.EnumGrade;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Entities;

public class Group : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Grade Grade { get; set; }
    public GroupType GroupType { get; set; }

    // Nullable لأن مجموعة الأونلاين ممكن تبقى من غير ميعاد سنتر
    public DayOfWeek? DayOfWeek { get; set; }
    public TimeOnly? StartTime { get; set; }

    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<StudentProfile> Students { get; set; } = new List<StudentProfile>();
}
