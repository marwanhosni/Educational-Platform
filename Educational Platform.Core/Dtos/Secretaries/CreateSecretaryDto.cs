using System.ComponentModel.DataAnnotations;

namespace Educational_Platform.Core.Dtos.Secretaries;

public class CreateSecretaryDto
{
    [Required(ErrorMessage = "اسم السكرتيرة مطلوب")]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [MinLength(8, ErrorMessage = "كلمة المرور يجب ألا تقل عن 8 أحرف وأرقام")]
    public string Password { get; set; } = string.Empty;
}