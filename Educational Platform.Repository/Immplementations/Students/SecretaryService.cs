using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Secretaries;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Educational_Platform.Repository.Immplementations;

public class SecretaryService : ISecretaryService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditService _auditService;

    public SecretaryService(UserManager<ApplicationUser> userManager, IAuditService auditService)
    {
        _userManager = userManager;
        _auditService = auditService;
    }

    public async Task<ApiResponse<List<SecretaryResponseDto>>> GetAllSecretariesAsync()
    {
        var secretaries = await _userManager.GetUsersInRoleAsync(Roles.Secretary);

        var result = secretaries.Select(s => new SecretaryResponseDto
        {
            Id = s.Id,
            FullName = s.FullName,
            Email = s.Email ?? "",
            PhoneNumber = s.PhoneNumber ?? "",
            IsActive = s.IsActive,
            CreatedAt = s.CreatedAt
        }).OrderByDescending(s => s.CreatedAt).ToList();

        return ApiResponse<List<SecretaryResponseDto>>.SuccessResult(result, "تم جلب حسابات السكرتارية بنجاح");
    }

    public async Task<ApiResponse<SecretaryResponseDto>> CreateSecretaryAsync(CreateSecretaryDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            return ApiResponse<SecretaryResponseDto>.Failure("EMAIL_EXISTS", "البريد الإلكتروني مسجل بالفعل");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            IsActive = true,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("، ", createResult.Errors.Select(e => e.Description));
            return ApiResponse<SecretaryResponseDto>.Failure("CREATION_FAILED", errors);
        }

        await _userManager.AddToRoleAsync(user, Roles.Secretary);

        await _auditService.LogAsync("CreateSecretary", "ApplicationUser", user.Id, $"تم إنشاء حساب سكرتيرة جديدة: {user.FullName}");

        var response = new SecretaryResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber ?? "",
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };

        return ApiResponse<SecretaryResponseDto>.SuccessResult(response, "تم إنشاء حساب السكرتيرة بنجاح");
    }

    public async Task<ApiResponse<bool>> ToggleSecretaryStatusAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return ApiResponse<bool>.Failure("USER_NOT_FOUND", "المستخدم غير موجود");

        var isSecretary = await _userManager.IsInRoleAsync(user, Roles.Secretary);
        if (!isSecretary)
            return ApiResponse<bool>.Failure("NOT_SECRETARY", "هذا الحساب ليس حساب سكرتيرة");

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        var statusName = user.IsActive ? "تفعيل" : "تعطيل";
        await _auditService.LogAsync("ToggleSecretaryStatus", "ApplicationUser", user.Id, $"تم {statusName} حساب السكرتيرة: {user.FullName}");

        return ApiResponse<bool>.SuccessResult(user.IsActive, $"تم {statusName} الحساب بنجاح");
    }
}