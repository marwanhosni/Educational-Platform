using Educational_Platform.Core.EnumGrade;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Entities;
public class StudentProfile : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public Grade Grade { get; set; }
    public StudentType StudentType { get; set; }
    public StudentStatus Status { get; set; } = StudentStatus.Pending;
    public string? StudentCode { get; set; }
    public string ParentPhone { get; set; } = string.Empty;

    // Null لحد ما الطالب يتقبل ويتحدد له مجموعة
    public int? GroupId { get; set; }
    public Group? Group { get; set; }

    public string? RejectReason { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? ApprovedById { get; set; }   // Id بتاع الأدمن أو السكرتيرة
}
