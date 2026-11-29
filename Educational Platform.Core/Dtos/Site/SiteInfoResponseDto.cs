namespace Educational_Platform.Core.Dtos.Site;

public class SiteInfoResponseDto
{
    public string PlatformName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string? TeacherBio { get; set; }
    public string? TeacherPhotoUrl { get; set; }
}