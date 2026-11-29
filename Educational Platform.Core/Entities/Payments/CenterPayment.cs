using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Entities;

public class CenterPayment : BaseEntity
{
    public int StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int Month { get; set; }  
    public int Year { get; set; }   

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    public string? ReceiptUrl { get; set; }

    public string? TransactionReference { get; set; }

    public string? ApprovedById { get; set; }
    public ApplicationUser? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }

    public string? RejectReason { get; set; }

    public string? Notes { get; set; }
}