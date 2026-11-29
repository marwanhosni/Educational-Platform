using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Dtos.PaymentGateway;

public class CheckoutRequestDto
{
    public PaymentItemType ItemType { get; set; } // Course, Lesson, CenterMonthly
    public int ItemId { get; set; } // CourseId أو LessonId أو CenterPaymentId
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.ElectronicGateway;
}

public class CheckoutResponseDto
{
    public string TransactionReference { get; set; } = string.Empty; //Transaction reference number
    public string PaymentUrl { get; set; } = string.Empty; // Paymob payment page link
    public decimal Amount { get; set; }
    public string ItemTitle { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

// An object to receive the Webhook notification from Paymob
public class PaymobWebhookPayload
{
    public PaymobWebhookObj? Obj { get; set; }
    public string? Type { get; set; }
}

public class PaymobWebhookObj
{
    public long Id { get; set; } // Paymob Transaction ID
    public bool Success { get; set; }
    public bool Pending { get; set; }
    public decimal AmountCents { get; set; } 
    public PaymobOrder? Order { get; set; }
    public PaymobData? Data { get; set; }
}

public class PaymobOrder
{
    public long Id { get; set; }
    public decimal AmountCents { get; set; }
    public string? MerchantOrderId { get; set; } 
}

public class PaymobData
{
    public string? Message { get; set; }
}

public class SimulatePaymentWebhookDto
{
    public string TransactionReference { get; set; } = string.Empty;
    public bool IsSuccess { get; set; } = true;
}