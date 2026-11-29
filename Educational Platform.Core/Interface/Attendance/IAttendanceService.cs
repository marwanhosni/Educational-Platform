using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Attendance;
using static Educational_Platform.Core.Dtos.Attendance.ScanBarcodeDto;

namespace Educational_Platform.Core.Interface;

public interface IAttendanceService
{
    Task<ApiResponse<AttendanceSessionResponseDto>> CreateSessionAsync(CreateAttendanceSessionDto dto, string createdByUserId);

    Task<ApiResponse<List<AttendanceSessionResponseDto>>> GetSessionsByGroupAsync(int groupId);

    Task<ApiResponse<ScanBarcodeResultDto>> ScanBarcodeAsync(ScanBarcodeDto dto, string scannedByUserId);

    Task<ApiResponse<SessionSheetResponseDto>> GetSessionSheetAsync(int sessionId);

    Task<ApiResponse<bool>> UpdateBulkAttendanceAsync(BulkAttendanceUpdateDto dto);

    Task<ApiResponse<List<AbsentStudentReportDto>>> GetSessionAbsenteesAsync(int sessionId);
}