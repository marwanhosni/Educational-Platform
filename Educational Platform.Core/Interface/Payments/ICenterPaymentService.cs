using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Payments;
using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Interface;

public interface ICenterPaymentService
{
    // For Sceratery
    Task<ApiResponse<CenterPaymentResponseDto>> RecordCashPaymentAsync(RecordCashPaymentDto dto, string secretaryUserId);
    Task<ApiResponse<List<CenterPaymentResponseDto>>> GetPendingReceiptsAsync(int? groupId);
    Task<ApiResponse<CenterPaymentResponseDto>> ApprovePaymentAsync(int paymentId, string secretaryUserId);
    Task<ApiResponse<CenterPaymentResponseDto>> RejectPaymentAsync(int paymentId, string secretaryUserId, string reason);
    Task<ApiResponse<List<UnpaidStudentDto>>> GetUnpaidStudentsAsync(int? groupId, int month, int year);

    // For Student
    Task<ApiResponse<CenterPaymentResponseDto>> SubmitReceiptPaymentAsync(string userId, int month, int year, PaymentMethod method, Stream receiptStream, string originalFileName, string? transactionRef);
    Task<ApiResponse<List<CenterPaymentResponseDto>>> GetMyPaymentsHistoryAsync(string userId);
}