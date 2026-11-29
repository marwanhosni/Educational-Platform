using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Registrations;
using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Interface;

public interface IRegistrationService
{
    Task<ApiResponse<List<PendingStudentDto>>> GetPendingRegistrationsAsync(Grade? grade = null, StudentType? type = null);
    Task<ApiResponse<PendingStudentDto>> GetRegistrationDetailsAsync(int profileId);
    Task<ApiResponse<bool>> ApproveRegistrationAsync(int profileId, ApproveStudentDto dto, string approverUserId, bool isAdmin);
    Task<ApiResponse<bool>> RejectRegistrationAsync(int profileId, RejectStudentDto dto, string approverUserId);
    Task<ApiResponse<StaffSummaryDto>> GetStaffSummaryAsync();
}