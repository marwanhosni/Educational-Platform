using Educational_Platform.Core.Interface;
using Educational_Platform.Helpers;
using Educational_Platform.Repository;
using Educational_Platform.Repository.Immplementations;

namespace Educational_Platform.Extensions;

public static class ApplicationServicesExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddDataProtection();
        services.AddHttpContextAccessor();

        // AutoMapper
        services.AddAutoMapper(typeof(MappingProfiles));

        // Application Services (DI)
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<ISecretaryService, SecretaryService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<ISiteSettingService, SiteSettingService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<ICenterPaymentService, CenterPaymentService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IExamService, ExamService>();
        services.AddScoped<IPaymentGatewayService, PaymentGatewayService>();
        services.AddScoped<IAttendanceService, AttendanceService>();

        return services;
    }
}
