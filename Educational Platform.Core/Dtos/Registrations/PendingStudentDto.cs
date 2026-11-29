using Educational_Platform.Core.EnumGrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Registrations;
public class PendingStudentDto
{
    public int StudentProfileId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string ParentPhone { get; set; } = string.Empty;
    public Grade Grade { get; set; }
    public StudentType StudentType { get; set; }
    public DateTime CreatedAt { get; set; }
    // روابط واتساب جاهزة للضغط المباشر 📲
    public string StudentWhatsAppUrl => BuildWhatsAppUrl(PhoneNumber);
    public string ParentWhatsAppUrl => BuildWhatsAppUrl(ParentPhone);
    private static string BuildWhatsAppUrl(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return string.Empty;
        var cleanPhone = phone.Trim().Replace("+", "").Replace(" ", "");
        // لو الرقم مصري بيبدأ بـ 01 بنحط كود مصر 20
        if (cleanPhone.StartsWith("01")) cleanPhone = "2" + cleanPhone;
        return $"https://wa.me/{cleanPhone}";
    }
}