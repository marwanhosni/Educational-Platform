using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Groups;
public class UpdateGroupDto : CreateGroupDto
{
    public bool IsActive { get; set; }
}