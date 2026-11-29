using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Groups;
public class MoveStudentGroupDto
{
    [Required]
    public int StudentProfileId { get; set; }
    [Required]
    public int NewGroupId { get; set; }
}