using Educational_Platform.Core.EnumGrade;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Groups;
public class CreateGroupDto
{
    [Required(ErrorMessage = "اسم المجموعة مطلوب")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "المرحلة الدراسية مطلوبة")]
    public Grade Grade { get; set; }

    [Required(ErrorMessage = "نوع المجموعة مطلوب (سنتر أو أونلاين)")]
    public GroupType GroupType { get; set; }
    
    public DayOfWeek? DayOfWeek { get; set; } // الأحد = Sunday, الإثنين = Monday...
    
    public TimeOnly? StartTime { get; set; }  // موعد البدء (مثلاً 17:00)

    [Required(ErrorMessage = "سعة المجموعة مطلوبة")]
    [Range(1, 1000, ErrorMessage = "السعة يجب أن تكون بين 1 و 1000 طالب")]
    public int Capacity { get; set; }
}
