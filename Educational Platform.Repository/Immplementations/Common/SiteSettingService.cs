using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Site;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace Educational_Platform.Repository.Immplementations;

public class SiteSettingService : ISiteSettingService
{
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;

    public SiteSettingService(AppDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<ApiResponse<SiteInfoResponseDto>> GetSiteInfoAsync()
    {
        var settings = await _context.SiteSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new SiteSettings();
            _context.SiteSettings.Add(settings);
            await _context.SaveChangesAsync();
        }

        var response = new SiteInfoResponseDto
        {
            PlatformName = settings.PlatformName,
            TeacherName = settings.TeacherName,
            SubjectName = settings.SubjectName,
            TeacherBio = settings.TeacherBio,
            TeacherPhotoUrl = settings.TeacherPhotoUrl
        };

        return ApiResponse<SiteInfoResponseDto>.SuccessResult(response);
    }

    public Task<ApiResponse<List<GradeResponseDto>>> GetGradesAsync()
    {
        var grades = Enum.GetValues<Grade>()
            .Select(g => new GradeResponseDto
            {
                Value = (int)g,
                Name = g.ToString(),
                ArabicName = GetGradeArabic(g)
            })
            .ToList();

        return Task.FromResult(ApiResponse<List<GradeResponseDto>>.SuccessResult(grades));
    }

    public async Task<ApiResponse<SiteInfoResponseDto>> UpdateSiteSettingsAsync(UpdateSiteSettingsDto dto)
    {
        var settings = await _context.SiteSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new SiteSettings();
            _context.SiteSettings.Add(settings);
        }

        settings.PlatformName = dto.PlatformName;
        settings.TeacherName = dto.TeacherName;
        settings.SubjectName = dto.SubjectName;
        settings.TeacherBio = dto.TeacherBio;

        if (!string.IsNullOrWhiteSpace(dto.TeacherPhotoUrl))
        {
            settings.TeacherPhotoUrl = dto.TeacherPhotoUrl;
        }

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Update", "SiteSettings", settings.Id.ToString(), "تم تحديث إعدادات المنصة وبيانات المعلم");

        var response = new SiteInfoResponseDto
        {
            PlatformName = settings.PlatformName,
            TeacherName = settings.TeacherName,
            SubjectName = settings.SubjectName,
            TeacherBio = settings.TeacherBio,
            TeacherPhotoUrl = settings.TeacherPhotoUrl 
        };

        return ApiResponse<SiteInfoResponseDto>.SuccessResult(response, "تم تحديث إعدادات المنصة بنجاح");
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
}