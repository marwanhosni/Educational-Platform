using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Student;

namespace Educational_Platform.Core.Interface;

public interface IStudentService
{
    Task<ApiResponse<StudentProfileResponseDto>> GetProfileAsync(string userId);
    Task<ApiResponse<StudentMyGroupDto>> GetMyGroupAsync(string userId);
}