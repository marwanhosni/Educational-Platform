using System.ComponentModel.DataAnnotations;

namespace Educational_Platform.Core.Dtos.Registrations;

public class RejectStudentDto
{
    [MaxLength(500, ErrorMessage = "سبب الرفض يجب ألا يتعدى 500 حرف")]
    public string? Reason { get; set; }
}