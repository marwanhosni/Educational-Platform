using System.ComponentModel.DataAnnotations;

namespace Educational_Platform.Core.Dtos.Payments;

public class RecordCashPaymentDto
{
    [Required(ErrorMessage = "معرف الطالب مطلوب")]
    public int StudentProfileId { get; set; }

    [Range(1, 12, ErrorMessage = "رقم الشهر يجب أن يكون بين 1 و 12")]
    public int Month { get; set; }

    [Range(2025, 2035, ErrorMessage = "السنة غير صالحة")]
    public int Year { get; set; }

    // For Discount For Aspecial Student 
    public decimal? CustomAmount { get; set; }

    public string? Notes { get; set; }
}