using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Site;

namespace Educational_Platform.Core.Interface;

public interface ISiteSettingService
{
    Task<ApiResponse<SiteInfoResponseDto>> GetSiteInfoAsync();
    Task<ApiResponse<List<GradeResponseDto>>> GetGradesAsync();
    Task<ApiResponse<SiteInfoResponseDto>> UpdateSiteSettingsAsync(UpdateSiteSettingsDto dto);
}