using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Groups;
public class GroupDetailsDto : GroupResponseDto
{
    public List<GroupStudentDto> Students { get; set; } = new();
}
public class GroupStudentDto
{
    public int StudentProfileId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string ParentPhone { get; set; } = string.Empty;
    public DateTime? ApprovedAt { get; set; }
}
