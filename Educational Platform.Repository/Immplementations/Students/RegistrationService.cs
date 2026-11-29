using AutoMapper;
using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Registrations;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace Educational_Platform.Repository.Immplementations;

public class RegistrationService : IRegistrationService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;

    public RegistrationService(AppDbContext context, IMapper mapper, IAuditService auditService)
    {
        _context = context;
        _mapper = mapper;
        _auditService = auditService;
    }

    public async Task<ApiResponse<List<PendingStudentDto>>> GetPendingRegistrationsAsync(Grade? grade = null, StudentType? type = null)
    {
        var query = _context.StudentProfiles
            .Include(s => s.User)
            .Where(s => s.Status == StudentStatus.Pending)
            .AsNoTracking();

        if (grade.HasValue)
            query = query.Where(s => s.Grade == grade.Value);

        if (type.HasValue)
            query = query.Where(s => s.StudentType == type.Value);

        var pendingStudents = await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
        var result = _mapper.Map<List<PendingStudentDto>>(pendingStudents);

        return ApiResponse<List<PendingStudentDto>>.SuccessResult(result, "تم جلب طلبات التسجيل المعلقة بنجاح");
    }

    public async Task<ApiResponse<PendingStudentDto>> GetRegistrationDetailsAsync(int profileId)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == profileId);

        if (student == null)
            return ApiResponse<PendingStudentDto>.Failure("STUDENT_NOT_FOUND", "بيانات الطالب غير موجودة");

        var result = _mapper.Map<PendingStudentDto>(student);
        return ApiResponse<PendingStudentDto>.SuccessResult(result, "تم جلب بيانات الطالب بنجاح");
    }

    public async Task<ApiResponse<bool>> ApproveRegistrationAsync(int profileId, ApproveStudentDto dto, string approverUserId, bool isAdmin)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == profileId);

        if (student == null)
            return ApiResponse<bool>.Failure("STUDENT_NOT_FOUND", "بيانات الطالب غير موجودة");

        if (student.Status != StudentStatus.Pending)
            return ApiResponse<bool>.Failure("ALREADY_PROCESSED", "تمت معالجة هذا الطلب من قبل بالفعل");

        var group = await _context.Groups
            .Include(g => g.Students)
            .FirstOrDefaultAsync(g => g.Id == dto.GroupId);

        if (group == null || !group.IsActive)
            return ApiResponse<bool>.Failure("GROUP_INVALID", "المجموعة المختارة غير موجودة أو معطلة");

        if (group.Grade != student.Grade)
            return ApiResponse<bool>.Failure("GRADE_MISMATCH", "المرحلة الدراسية للمجموعة لا تتطابق مع مرحلة الطالب");

        var currentCount = group.Students.Count(s => s.Status == StudentStatus.Approved);
        if (currentCount >= group.Capacity && !isAdmin)
        {
            return ApiResponse<bool>.Failure("GROUP_FULL", "هذه المجموعة ممتلئة بالكامل. فقط الأدمن لديه صلاحية تجاوز السعة.");
        }

        student.Status = StudentStatus.Approved;
        student.GroupId = group.Id;
        student.ApprovedAt = DateTime.UtcNow;
        student.StudentCode = $"STU{student.Id:D4}";
        student.ApprovedById = approverUserId;
        student.RejectReason = null; 

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            "ApproveStudent",
            "StudentProfile",
            student.Id.ToString(),
            $"تم قبول الطالب {student.User.FullName} وتسكينه في [{group.Name}]"
        );

        return ApiResponse<bool>.SuccessResult(true, $"تم قبول الطالب {student.User.FullName} وتسكينه في {group.Name} بنجاح");
    }

    public async Task<ApiResponse<bool>> RejectRegistrationAsync(int profileId, RejectStudentDto dto, string approverUserId)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == profileId);

        if (student == null)
            return ApiResponse<bool>.Failure("STUDENT_NOT_FOUND", "بيانات الطالب غير موجودة");

        student.Status = StudentStatus.Rejected;
        student.RejectReason = dto.Reason;
        student.ApprovedById = approverUserId;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            "RejectStudent",
            "StudentProfile",
            student.Id.ToString(),
            $"تم رفض طلب الطالب {student.User.FullName}. السبب: {dto.Reason ?? "بدون سبب"}"
        );

        return ApiResponse<bool>.SuccessResult(true, "تم رفض طلب التسجيل بنجاح");
    }

    // 5. إحصائيات لوحة التحكم للموظفين (Staff Summary)
    public async Task<ApiResponse<StaffSummaryDto>> GetStaffSummaryAsync()
    {
        var summary = new StaffSummaryDto
        {
            PendingRequestsCount = await _context.StudentProfiles.CountAsync(s => s.Status == StudentStatus.Pending),
            ApprovedStudentsCount = await _context.StudentProfiles.CountAsync(s => s.Status == StudentStatus.Approved),
            RejectedStudentsCount = await _context.StudentProfiles.CountAsync(s => s.Status == StudentStatus.Rejected),
            SuspendedStudentsCount = await _context.StudentProfiles.CountAsync(s => s.Status == StudentStatus.Suspended),
            TotalGroupsCount = await _context.Groups.CountAsync(g => g.IsActive)
        };

        return ApiResponse<StaffSummaryDto>.SuccessResult(summary, "تم جلب الإحصائيات بنجاح");
    }
}