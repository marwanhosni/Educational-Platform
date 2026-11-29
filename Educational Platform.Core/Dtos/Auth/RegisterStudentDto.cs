using Educational_Platform.Core.EnumGrade;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Auth;
public class RegisterStudentDto
{
    [Required(ErrorMessage = "الاسم بالكامل مطلوب")]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم هاتف الطالب مطلوب")]
    [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم هاتف ولي الأمر مطلوب")]
    [Phone(ErrorMessage = "رقم هاتف ولي الأمر غير صحيح")]
    public string ParentPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [MinLength(8, ErrorMessage = "كلمة المرور يجب ألا تقل عن 8 أحرف وأرقام")]

    public string Password { get; set; } = string.Empty;
    [Required(ErrorMessage = "المرحلة الدراسية مطلوبة")]

    public Grade Grade { get; set; }
    [Required(ErrorMessage = "نوع الحضور مطلوب (سنتر أو أونلاين)")]

    public StudentType StudentType { get; set; }
}