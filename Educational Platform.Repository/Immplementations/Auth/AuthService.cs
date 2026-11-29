using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Auth;
using Educational_Platform.Core.Entities.Jwt;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.Configuration;

namespace Educational_Platform.Repository.Immplementations;
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly JwtSettings _jwtSettings;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _config;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context,
        ITokenService tokenService,
        IOptions<JwtSettings> jwtSettings,
         IMapper mapper,
         IEmailService emailService,
         IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
        _mapper = mapper;
        _emailService = emailService;
        _config = configuration;
    }
    
    public async Task<ApiResponse<string>> RegisterStudentAsync(RegisterStudentDto dto)
    {
        var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
        if (existingEmail != null)
        {
            return ApiResponse<string>.Failure("EMAIL_EXISTS", "البريد الإلكتروني مسجل بالفعل");
        }
        var existingPhone = await _userManager.Users.AnyAsync(u => u.PhoneNumber == dto.PhoneNumber);
        if (existingPhone)
        {
            return ApiResponse<string>.Failure("PHONE_EXISTS", "رقم الهاتف مسجل بالفعل لطالب آخر");
        }

        var user = _mapper.Map<ApplicationUser>(dto);

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join("، ", result.Errors.Select(e => e.Description));
            return ApiResponse<string>.Failure("REGISTRATION_FAILED", errors);
        }

        await _userManager.AddToRoleAsync(user, Roles.Student);
        var studentProfile = _mapper.Map<StudentProfile>(dto);
        studentProfile.UserId = user.Id;

        _context.StudentProfiles.Add(studentProfile);
        await _context.SaveChangesAsync();

        return ApiResponse<string>.SuccessResult(
            user.Id,
            "تم تسجيل حسابك بنجاح! حسابك الآن قيد المراجعة، وسيتم التواصل معك لتحديد المجموعة وتفعيل الحساب."
        );
    }
    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.EmailOrPhone)
           ?? await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == dto.EmailOrPhone);
        if (user == null || !user.IsActive)
        {
            return ApiResponse<AuthResponseDto>.Failure("INVALID_CREDENTIALS", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (signInResult.IsLockedOut)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                "ACCOUNT_LOCKED",
                "تم قفل الحساب مؤقتاً لكثرة المحاولات الخاطئة. برجاء المحاولة بعد 15 دقيقة."
            );
        }
        if (!signInResult.Succeeded)
        {
            return ApiResponse<AuthResponseDto>.Failure("INVALID_CREDENTIALS", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? Roles.Student;
        // تطبيق قواعد البيزنس الخاصة بحالة الطالب (Student Status Rules)
        if (primaryRole == Roles.Student)
        {
            var studentProfile = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == user.Id);
            if (studentProfile == null)
            {
                return ApiResponse<AuthResponseDto>.Failure("PROFILE_NOT_FOUND", "ملف بيانات الطالب غير موجود، يرجى التواصل مع الإدارة");
            }
            if (studentProfile.Status == StudentStatus.Pending)
            {
                return ApiResponse<AuthResponseDto>.Failure(
                    "ACCOUNT_PENDING",
                    "حسابك قيد المراجعة من قِبل إدارة المنصة، سيتم تفعيله فور تسكينك في مجموعة."
                );
            }
            if (studentProfile.Status == StudentStatus.Rejected)
            {
                var reason = string.IsNullOrEmpty(studentProfile.RejectReason)
                    ? "لم يتم استيفاء شروط التسجيل"
                    : studentProfile.RejectReason;
                return ApiResponse<AuthResponseDto>.Failure(
                    "ACCOUNT_REJECTED",
                    $"تم رفض طلب التسجيل. السبب: {reason}"
                );
            }
            if (studentProfile.Status == StudentStatus.Suspended)
            {
                return ApiResponse<AuthResponseDto>.Failure(
                    "ACCOUNT_SUSPENDED",
                    "تم إيقاف حسابك مؤقتاً، يرجى التواصل مع إدارة مستر حسني إبراهيم."
                );
            }
        }
        // إذا كان الحساب معتمد (Approved) أو كان أدمن/سكرتيرة: نقوم بإصدار التوكنز
        return await GenerateAuthResponseAsync(user, primaryRole);
    }

    public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
    {
        var tokenHash = _tokenService.HashToken(refreshToken);
        var existingToken = await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        if (existingToken == null || !existingToken.IsActive)
        {
            return ApiResponse<AuthResponseDto>.Failure("INVALID_REFRESH_TOKEN", "رمز التجديد غير صالح أو منتهي الصلاحية");
        }
        var user = existingToken.User;
        if (!user.IsActive)
        {
            return ApiResponse<AuthResponseDto>.Failure("USER_INACTIVE", "تم تعطيل هذا الحساب");
        }
        // (Token Rotation):   
        existingToken.RevokedAt = DateTime.UtcNow;
        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? Roles.Student;

        var newRefreshToken = _tokenService.GenerateRefreshToken(); 
        var newRefreshTokenHash = _tokenService.HashToken(newRefreshToken);
        existingToken.ReplacedByTokenHash = newRefreshTokenHash;
        var newRefreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(newRefreshTokenEntity);
        await _context.SaveChangesAsync();

        var newAccessToken = await _tokenService.CreateAccessTokenAsync(user);
        var response = new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            Role = primaryRole
        };
        return ApiResponse<AuthResponseDto>.SuccessResult(response, "تم تجديد التوكن بنجاح");
    }

    public async Task<ApiResponse<bool>> RevokeTokenAsync(string refreshToken)
    {
        var tokenHash = _tokenService.HashToken(refreshToken);
        var token = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
        if (token == null || !token.IsActive)
        {
            return ApiResponse<bool>.Failure("INVALID_TOKEN", "رمز التجديد غير موجود أو تم إبطاله بالفعل");
        }
        token.RevokedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResult(true, "تم تسجيل الخروج بنجاح");
    }

    public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse<string>.SuccessResult("", "إذا كان البريد مسجلاً لدينا، فسيتم إرسال رابط إعادة التعيين إلى بريدك الإلكتروني.");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var frontendBaseUrl = _config["ClientApp:BaseUrl"] ?? "http://localhost:3000";
        var encodedToken = Uri.EscapeDataString(token);
        var resetLink = $"{frontendBaseUrl}/reset-password?email={user.Email}&token={encodedToken}";

        var emailBody = $@"
        <div style='font-family: Arial, sans-serif; direction: rtl; text-align: right; padding: 20px;'>
            <h2 style='color: #2c3e50;'>مرحباً {user.FullName}،</h2>
            <p>لقد استلمنا طلباً لإعادة تعيين كلمة المرور الخاصة بحسابك في منصة <strong>مستر حسني إبراهيم</strong>.</p>
            <p>يمكنك تغيير كلمة المرور بالضغط على الزر التالي:</p>
            <div style='margin: 25px 0;'>
                <a href='{resetLink}' style='background-color: #3498db; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold;'>إعادة تعيين كلمة المرور</a>
            </div>
            <p style='color: #7f8c8d; font-size: 13px;'>إذا لم تطلب هذا، يمكنك تجاهل هذه الرسالة بأمان.</p>
        </div>";

        await _emailService.SendEmailAsync(user.Email!, "إعادة تعيين كلمة المرور - منصة مستر حسني إبراهيم", emailBody);
        return ApiResponse<string>.SuccessResult("", "تم إرسال رابط إعادة تعيين كلمة المرور إلى بريدك الإلكتروني بنجاح.");
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse<bool>.Failure("INVALID_REQUEST", "طلب إعادة التعيين غير صالح");
        }
        var decodedToken = Uri.UnescapeDataString(dto.Token);
        var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join("، ", result.Errors.Select(e => e.Description));
            return ApiResponse<bool>.Failure("RESET_FAILED", errors);
        }
        return ApiResponse<bool>.SuccessResult(true, "تم إعادة تعيين كلمة المرور بنجاح، يمكنك الآن تسجيل الدخول بكلمة المرور الجديدة.");
    }
    private async Task<ApiResponse<AuthResponseDto>> GenerateAuthResponseAsync(ApplicationUser user, string role)
    {
        var accessToken = await _tokenService.CreateAccessTokenAsync(user);
        var rawRefreshToken = _tokenService.GenerateRefreshToken();
        var hashedRefreshToken = _tokenService.HashToken(rawRefreshToken);
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hashedRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(refreshTokenEntity);
        await _context.SaveChangesAsync();
        var authResponse = new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            Role = role
        };
        return ApiResponse<AuthResponseDto>.SuccessResult(authResponse, "تم تسجيل الدخول بنجاح");
    }

}
