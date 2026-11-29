using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Dtos.Payments;

public class CenterPaymentResponseDto
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentPhone { get; set; } = string.Empty;
    public string ParentPhone { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public Grade Grade { get; set; }
    public string GradeArabic { get; set; } = string.Empty;
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string PaymentMethodArabic { get; set; } = string.Empty;
    public PaymentStatus PaymentStatus { get; set; }
    public string PaymentStatusArabic { get; set; } = string.Empty;
    public string? ReceiptUrl { get; set; }
    public string? TransactionReference { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectReason { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}