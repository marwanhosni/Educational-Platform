using System.ComponentModel.DataAnnotations;

namespace Educational_Platform.Core.Dtos.Payments;

public class RejectPaymentDto
{
    [Required(ErrorMessage = "سبب الرفض مطلوب للتوضيح للطالب")]
    [MaxLength(500, ErrorMessage = "سبب الرفض لا يجب أن يتجاوز 500 حرف")]
    public string Reason { get; set; } = string.Empty;
}