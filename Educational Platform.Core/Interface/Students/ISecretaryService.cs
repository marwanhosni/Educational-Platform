using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Secretaries;

namespace Educational_Platform.Core.Interface;

public interface ISecretaryService
{
    Task<ApiResponse<List<SecretaryResponseDto>>> GetAllSecretariesAsync();
    Task<ApiResponse<SecretaryResponseDto>> CreateSecretaryAsync(CreateSecretaryDto dto);
    Task<ApiResponse<bool>> ToggleSecretaryStatusAsync(string id);
}