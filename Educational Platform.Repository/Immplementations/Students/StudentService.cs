using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Student;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace Educational_Platform.Repository.Immplementations;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<StudentProfileResponseDto>> GetProfileAsync(string userId)
    {
        var user = await _context.Users
            .Include(u => u.StudentProfile)
                .ThenInclude(p => p!.Group)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null || user.StudentProfile == null)
        {
            return ApiResponse<StudentProfileResponseDto>.Failure("USER_NOT_FOUND", "بيانات الطالب غير موجودة");
        }

        var profile = user.StudentProfile;

        var response = new StudentProfileResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            ParentPhone = profile.ParentPhone,
            Grade = profile.Grade,
            GradeArabic = GetGradeArabic(profile.Grade),
            StudentType = profile.StudentType,
            Status = profile.Status,
            GroupId = profile.GroupId,
            GroupName = profile.Group?.Name,
            CreatedAt = profile.CreatedAt,
            StudentTypeArabic = GetStudentTypeArabic(profile.StudentType),
            StudentCode = profile.StudentCode ?? $"STU{profile.Id:D4}",
        };

        return ApiResponse<StudentProfileResponseDto>.SuccessResult(response, "تم جلب بيانات البروفايل بنجاح");
    }

    public async Task<ApiResponse<StudentMyGroupDto>> GetMyGroupAsync(string userId)
    {
        var profile = await _context.StudentProfiles
            .Include(p => p.Group)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
        {
            return ApiResponse<StudentMyGroupDto>.Failure("STUDENT_NOT_FOUND", "حساب الطالب غير موجود");
        }

        if (profile.GroupId == null || profile.Group == null)
        {
            return ApiResponse<StudentMyGroupDto>.Failure("NO_GROUP_ASSIGNED", "لم يتم تسكينك في مجموعة دراسية بعد. يرجى التواصل مع الإدارة");
        }

        var group = profile.Group;

        var response = new StudentMyGroupDto
        {
            Id = group.Id,
            Name = group.Name,
            Grade = group.Grade,
            GradeArabic = GetGradeArabic(group.Grade),
            GroupType = group.GroupType,
            DayOfWeek = group.DayOfWeek,
            DayOfWeekArabic = group.DayOfWeek.HasValue ? GetDayOfWeekArabic(group.DayOfWeek.Value) : null,
            StartTime = group.StartTime
        };

        return ApiResponse<StudentMyGroupDto>.SuccessResult(response, "تم جلب بيانات مجموعتك بنجاح");
    }

    private static string GetGradeArabic(Grade grade) => grade switch
    {
        Grade.Prep1 => "الصف الأول الإعدادي",
        Grade.Prep2 => "الصف الثاني الإعدادي",
        Grade.Prep3 => "الصف الثالث الإعدادي",
        Grade.Secondary1 => "الصف الأول الثانوي",
        Grade.Secondary2 => "الصف الثاني الثانوي",
        Grade.Secondary3 => "الصف الثالث الثانوي",
        _ => grade.ToString()
    };

    private static string GetDayOfWeekArabic(DayOfWeek day) => day switch
    {
        DayOfWeek.Saturday => "السبت",
        DayOfWeek.Sunday => "الأحد",
        DayOfWeek.Monday => "الإثنين",
        DayOfWeek.Tuesday => "الثلاثاء",
        DayOfWeek.Wednesday => "الأربعاء",
        DayOfWeek.Thursday => "الخميس",
        DayOfWeek.Friday => "الجمعة",
        _ => day.ToString()
    };
    private static string GetStudentTypeArabic(StudentType type) => type switch
    {
        StudentType.Center => "طالب سنتر",
        StudentType.Online => "طالب أونلاين",
        StudentType.Hybrid => "طالب مدمج (سنتر + أونلاين)",
        _ => type.ToString()
    };
}