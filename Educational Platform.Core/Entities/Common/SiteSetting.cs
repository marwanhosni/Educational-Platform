using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Entities;
public class SiteSettings : BaseEntity
{
    public string PlatformName { get; set; } = "منصة مستر حسني إبراهيم";
    public string TeacherName { get; set; } = "مستر حسني إبراهيم";
    public string SubjectName { get; set; } = "دراسات اجتماعية";
    public string? TeacherBio { get; set; } = " كبير معلمي مدرسة أحمد عرابي الثانوية العسكرية وحاليا اللغات ع بنات \r\n أ/ حسني ابراهيم.";
    public string? TeacherPhotoUrl { get; set; } = null;
}