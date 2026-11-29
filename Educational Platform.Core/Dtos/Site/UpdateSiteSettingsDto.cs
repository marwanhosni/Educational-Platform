using System.ComponentModel.DataAnnotations;

namespace Educational_Platform.Core.Dtos.Site;

public class UpdateSiteSettingsDto
{
    [Required(ErrorMessage = "اسم المنصة مطلوب")]
    [MaxLength(150, ErrorMessage = "اسم المنصة لا يجب أن يتجاوز 150 حرفاً")]
    public string PlatformName { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم المعلم مطلوب")]
    [MaxLength(100, ErrorMessage = "اسم المعلم لا يجب أن يتجاوز 100 حرف")]
    public string TeacherName { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم المادة مطلوب")]
    [MaxLength(100, ErrorMessage = "اسم المادة لا يجب أن يتجاوز 100 حرف")]
    public string SubjectName { get; set; } = string.Empty;

    public string? TeacherBio { get; set; }

    [Url(ErrorMessage = "رابط صورة المعلم غير صالح")]
    public string? TeacherPhotoUrl { get; set; }
}