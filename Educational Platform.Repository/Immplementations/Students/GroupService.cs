using AutoMapper;
using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Groups;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace Educational_Platform.Repository.Immplementations;

public class GroupService : IGroupService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;

    public GroupService(AppDbContext context, IMapper mapper, IAuditService _auditService)
    {
        _context = context;
        _mapper = mapper;
        this._auditService = _auditService;
    }

    public async Task<ApiResponse<List<GroupResponseDto>>> GetAllGroupsAsync(Grade? grade = null, bool? activeOnly = null)
    {
        var query = _context.Groups
            .Include(g => g.Students)
            .AsNoTracking();

        if (grade.HasValue)
            query = query.Where(g => g.Grade == grade.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            query = query.Where(g => g.IsActive);

        var groups = await query.ToListAsync();
        var result = _mapper.Map<List<GroupResponseDto>>(groups);

        return ApiResponse<List<GroupResponseDto>>.SuccessResult(result, "تم جلب المجموعات بنجاح");
    }

    public async Task<ApiResponse<GroupDetailsDto>> GetGroupByIdAsync(int id)
    {
        var group = await _context.Groups
            .Include(g => g.Students.Where(s => s.Status == StudentStatus.Approved))
                .ThenInclude(s => s.User)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group == null)
            return ApiResponse<GroupDetailsDto>.Failure("GROUP_NOT_FOUND", "المجموعة غير موجودة");

        var result = _mapper.Map<GroupDetailsDto>(group);
        return ApiResponse<GroupDetailsDto>.SuccessResult(result, "تم جلب تفاصيل المجموعة");
    }

    public async Task<ApiResponse<GroupResponseDto>> CreateGroupAsync(CreateGroupDto dto)
    {
        var group = _mapper.Map<Group>(dto);

        _context.Groups.Add(group);
        await _context.SaveChangesAsync();

        // تسجيل العملية في الـ Audit Log
        await _auditService.LogAsync("CreateGroup", "Group", group.Id.ToString(), $"تم إنشاء مجموعة جديدة: {group.Name}");

        var result = _mapper.Map<GroupResponseDto>(group);
        return ApiResponse<GroupResponseDto>.SuccessResult(result, "تم إنشاء المجموعة بنجاح");
    }

    public async Task<ApiResponse<GroupResponseDto>> UpdateGroupAsync(int id, UpdateGroupDto dto)
    {
        var group = await _context.Groups.Include(g => g.Students).FirstOrDefaultAsync(g => g.Id == id);
        if (group == null)
            return ApiResponse<GroupResponseDto>.Failure("GROUP_NOT_FOUND", "المجموعة غير موجودة");

        _mapper.Map(dto, group);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("UpdateGroup", "Group", group.Id.ToString(), $"تم تعديل بيانات المجموعة: {group.Name}");

        var result = _mapper.Map<GroupResponseDto>(group);
        return ApiResponse<GroupResponseDto>.SuccessResult(result, "تم تعديل المجموعة بنجاح");
    }

    public async Task<ApiResponse<bool>> ToggleGroupStatusAsync(int id)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null)
            return ApiResponse<bool>.Failure("GROUP_NOT_FOUND", "المجموعة غير موجودة");

        group.IsActive = !group.IsActive;
        await _context.SaveChangesAsync();

        var statusName = group.IsActive ? "تفعيل" : "تعطيل";
        await _auditService.LogAsync("ToggleGroupStatus", "Group", group.Id.ToString(), $"تم {statusName} المجموعة: {group.Name}");

        return ApiResponse<bool>.SuccessResult(group.IsActive, $"تم {statusName} المجموعة بنجاح");
    }

    public async Task<ApiResponse<bool>> MoveStudentAsync(MoveStudentGroupDto dto, bool isAdmin)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.Id == dto.StudentProfileId);

        if (student == null)
            return ApiResponse<bool>.Failure("STUDENT_NOT_FOUND", "بيانات الطالب غير موجودة");

        var newGroup = await _context.Groups
            .Include(g => g.Students)
            .FirstOrDefaultAsync(g => g.Id == dto.NewGroupId);

        if (newGroup == null || !newGroup.IsActive)
            return ApiResponse<bool>.Failure("GROUP_INVALID", "المجموعة الجديدة غير موجودة أو تم تعطيلها");

        if (newGroup.Grade != student.Grade)
            return ApiResponse<bool>.Failure("GRADE_MISMATCH", "المرحلة الدراسية للمجموعة الجديدة لا تتطابق مع مرحلة الطالب");

        var currentCount = newGroup.Students.Count(s => s.Status == StudentStatus.Approved);
        if (currentCount >= newGroup.Capacity && !isAdmin)
        {
            return ApiResponse<bool>.Failure("GROUP_FULL", "عذراً، هذه المجموعة ممتلئة بالكامل. صلاحية تجاوز السعة متاحة للأدمن فقط.");
        }

        var oldGroupName = student.Group?.Name ?? "بدون مجموعة";
        student.GroupId = newGroup.Id;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            "MoveStudentGroup",
            "StudentProfile",
            student.Id.ToString(),
            $"تم نقل الطالب {student.User.FullName} من [{oldGroupName}] إلى [{newGroup.Name}]"
        );

        return ApiResponse<bool>.SuccessResult(true, $"تم نقل الطالب إلى {newGroup.Name} بنجاح");
    }
}