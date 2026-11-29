using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Groups;
using Educational_Platform.Core.EnumGrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Interface;

public interface IGroupService
{
    Task<ApiResponse<List<GroupResponseDto>>> GetAllGroupsAsync(Grade? grade = null, bool? activeOnly = null);
    Task<ApiResponse<GroupDetailsDto>> GetGroupByIdAsync(int id);
    Task<ApiResponse<GroupResponseDto>> CreateGroupAsync(CreateGroupDto dto);
    Task<ApiResponse<GroupResponseDto>> UpdateGroupAsync(int id, UpdateGroupDto dto);
    Task<ApiResponse<bool>> ToggleGroupStatusAsync(int id);
    Task<ApiResponse<bool>> MoveStudentAsync(MoveStudentGroupDto dto, bool isAdmin);
}