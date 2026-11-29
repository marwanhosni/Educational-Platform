using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Attendance;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.EntityFrameworkCore;
using static Educational_Platform.Core.Dtos.Attendance.ScanBarcodeDto;

namespace Educational_Platform.Repository.Immplementations;

public class AttendanceService : IAttendanceService
{
    private readonly AppDbContext _context;

    public AttendanceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<AttendanceSessionResponseDto>> CreateSessionAsync(CreateAttendanceSessionDto dto, string createdByUserId)
    {
        var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == dto.GroupId);
        if (group == null)
            return ApiResponse<AttendanceSessionResponseDto>.Failure("GROUP_NOT_FOUND", "المجموعة غير موجودة");

        var existingSession = await _context.AttendanceSessions
            .FirstOrDefaultAsync(s => s.GroupId == dto.GroupId && s.SessionDate == dto.SessionDate);

        if (existingSession != null)
            return ApiResponse<AttendanceSessionResponseDto>.Failure("SESSION_ALREADY_EXISTS", "تم فتح جلسة حضور لهذه المجموعة في هذا التاريخ بالفعل");

        var sessionTitle = string.IsNullOrWhiteSpace(dto.Title)
            ? $"حصة {dto.SessionDate:yyyy-MM-dd}"
            : dto.Title.Trim();

        var session = new AttendanceSession
        {
            GroupId = dto.GroupId,
            SessionDate = dto.SessionDate,
            Title = sessionTitle,
            CreatedById = createdByUserId
        };

        _context.AttendanceSessions.Add(session);
        await _context.SaveChangesAsync();

        var students = await _context.StudentProfiles
            .Where(s => s.GroupId == dto.GroupId && s.Status == StudentStatus.Approved)
            .ToListAsync();

        foreach (var student in students)
        {
            if (string.IsNullOrEmpty(student.StudentCode))
            {
                student.StudentCode = $"STU{student.Id:D4}";
            }

            session.Records.Add(new AttendanceRecord
            {
                AttendanceSessionId = session.Id,
                StudentProfileId = student.Id,
                Status = AttendanceStatus.Absent
            });
        }

        await _context.SaveChangesAsync();

        var response = new AttendanceSessionResponseDto
        {
            Id = session.Id,
            GroupId = group.Id,
            GroupName = group.Name,
            GradeArabic = GetGradeArabic(group.Grade),
            SessionDate = session.SessionDate,
            Title = session.Title,
            TotalStudents = students.Count,
            PresentCount = 0,
            AbsentCount = students.Count,
            LateCount = 0,
            ExcusedCount = 0,
            CreatedAt = session.CreatedAt
        };

        return ApiResponse<AttendanceSessionResponseDto>.SuccessResult(response, "تم فتح جلسة الحضور بنجاح");
    }

    public async Task<ApiResponse<List<AttendanceSessionResponseDto>>> GetSessionsByGroupAsync(int groupId)
    {
        var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == groupId);
        if (group == null)
            return ApiResponse<List<AttendanceSessionResponseDto>>.Failure("GROUP_NOT_FOUND", "المجموعة غير موجودة");

        var sessions = await _context.AttendanceSessions
            .Where(s => s.GroupId == groupId)
            .OrderByDescending(s => s.SessionDate)
            .ThenByDescending(s => s.Id)
            .Include(s => s.Records)
            .ToListAsync();

        var dtos = sessions.Select(s => new AttendanceSessionResponseDto
        {
            Id = s.Id,
            GroupId = group.Id,
            GroupName = group.Name,
            GradeArabic = GetGradeArabic(group.Grade),
            SessionDate = s.SessionDate,
            Title = s.Title,
            TotalStudents = s.Records.Count,
            PresentCount = s.Records.Count(r => r.Status == AttendanceStatus.Present),
            AbsentCount = s.Records.Count(r => r.Status == AttendanceStatus.Absent),
            LateCount = s.Records.Count(r => r.Status == AttendanceStatus.Late),
            ExcusedCount = s.Records.Count(r => r.Status == AttendanceStatus.Excused),
            CreatedAt = s.CreatedAt
        }).ToList();

        return ApiResponse<List<AttendanceSessionResponseDto>>.SuccessResult(dtos, "تم جلب جلسات الحضور بنجاح");
    }

    public async Task<ApiResponse<ScanBarcodeResultDto>> ScanBarcodeAsync(ScanBarcodeDto dto, string scannedByUserId)
    {
        var rawCode = dto.StudentCode?.Trim();
        if (string.IsNullOrEmpty(rawCode))
            return ApiResponse<ScanBarcodeResultDto>.Failure("INVALID_CODE", "يرجى مسح أو إدخال كود الطالب");

        bool isNumber = int.TryParse(rawCode, out int numericId);

        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.StudentCode == rawCode ||
                                      s.StudentCode == $"STU{rawCode}" ||
                                      (isNumber && s.Id == numericId));

        if (student == null)
            return ApiResponse<ScanBarcodeResultDto>.Failure("STUDENT_NOT_FOUND", "الطالب غير موجود");

        if (student.Status != StudentStatus.Approved)
            return ApiResponse<ScanBarcodeResultDto>.Failure("NOT_APPROVED", "هذا الطالب غير معتمد بعد في السنتر");

        if (student.GroupId == null)
            return ApiResponse<ScanBarcodeResultDto>.Failure("NO_GROUP", "الطالب غير مسكن في أي مجموعة دراسية");

        AttendanceSession? session = null;
        if (dto.SessionId.HasValue)
        {
            session = await _context.AttendanceSessions
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == dto.SessionId.Value);

            if (session == null)
                return ApiResponse<ScanBarcodeResultDto>.Failure("SESSION_NOT_FOUND", "جلسة الحضور غير موجودة");

            if (session.GroupId != student.GroupId)
            {
                return ApiResponse<ScanBarcodeResultDto>.Failure("GROUP_MISMATCH",
                    $"تنبيه: الطالب ينتمي لمجموعة '{student.Group?.Name}' وليس لهذه المجموعة ('{session.Group?.Name}')");
            }
        }
        else
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            session = await _context.AttendanceSessions
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.GroupId == student.GroupId && s.SessionDate == today);

            if (session == null)
            {
                return ApiResponse<ScanBarcodeResultDto>.Failure("NO_ACTIVE_SESSION",
                    $"لا توجد جلسة حضور مفتوحة لمجموعة الطالب ('{student.Group?.Name}') بتاريخ اليوم. يرجى فتح جلسة الحضور أولاً");
            }
        }

        var record = await _context.AttendanceRecords
            .FirstOrDefaultAsync(r => r.AttendanceSessionId == session.Id && r.StudentProfileId == student.Id);

        if (record == null)
        {
            record = new AttendanceRecord
            {
                AttendanceSessionId = session.Id,
                StudentProfileId = student.Id,
                Status = AttendanceStatus.Absent
            };
            _context.AttendanceRecords.Add(record);
        }

        if (record.Status == AttendanceStatus.Present)
        {
            var attendedTime = record.AttendedAt?.ToLocalTime().ToString("hh:mm tt") ?? "مسبقاً";
            return ApiResponse<ScanBarcodeResultDto>.Failure("ALREADY_ATTENDED",
                $"تم تسجيل حضور الطالب ({student.User.FullName}) مسبقاً في الساعة {attendedTime}");
        }

        var now = DateTime.UtcNow;
        var currentMonth = now.Month;
        var currentYear = now.Year;

        var isPaid = await _context.CenterPayments.AnyAsync(p =>
            p.StudentProfileId == student.Id &&
            p.Month == currentMonth &&
            p.Year == currentYear &&
            p.PaymentStatus == PaymentStatus.Approved);

        record.Status = AttendanceStatus.Present;
        record.AttendedAt = DateTime.UtcNow;
        record.ScannedById = scannedByUserId;
        record.IsPaymentWarningShown = !isPaid;

        await _context.SaveChangesAsync();

        var paymentMsg = isPaid
            ? $"المصاريف مسددة لشهر {currentMonth} بنجاح ✅"
            : $"⚠️ تنبيه: الطالب لم يسدد مصاريف شهر {currentMonth}!";

        var result = new ScanBarcodeResultDto
        {
            StudentProfileId = student.Id,
            StudentName = student.User.FullName,
            StudentCode = student.StudentCode ?? $"STU{student.Id:D4}",
            GroupName = session.Group?.Name ?? student.Group?.Name ?? string.Empty,
            Status = AttendanceStatus.Present,
            AttendedAt = record.AttendedAt.Value,
            HasPaidCurrentMonth = isPaid,
            PaymentStatusMessage = paymentMsg,
            ParentPhone = student.ParentPhone,
            Message = $"تم تسجيل حضور الطالب بنجاح في {record.AttendedAt.Value.ToLocalTime():hh:mm tt} - {paymentMsg}"
        };

        return ApiResponse<ScanBarcodeResultDto>.SuccessResult(result, result.Message);
    }

    public async Task<ApiResponse<SessionSheetResponseDto>> GetSessionSheetAsync(int sessionId)
    {
        var session = await _context.AttendanceSessions
            .Include(s => s.Group)
            .Include(s => s.Records)
                .ThenInclude(r => r.StudentProfile)
                    .ThenInclude(sp => sp.User)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            return ApiResponse<SessionSheetResponseDto>.Failure("SESSION_NOT_FOUND", "جلسة الحضور غير موجودة");

        var sessionMonth = session.SessionDate.Month;
        var sessionYear = session.SessionDate.Year;

        var studentIds = session.Records.Select(r => r.StudentProfileId).ToList();
        var paidStudentIds = await _context.CenterPayments
            .Where(p => studentIds.Contains(p.StudentProfileId) &&
                        p.Month == sessionMonth &&
                        p.Year == sessionYear &&
                        p.PaymentStatus == PaymentStatus.Approved)
            .Select(p => p.StudentProfileId)
            .Distinct()
            .ToListAsync();

        var studentsDto = session.Records.Select(r => new SessionStudentAttendanceDto
        {
            StudentProfileId = r.StudentProfileId,
            StudentName = r.StudentProfile.User.FullName,
            StudentCode = r.StudentProfile.StudentCode ?? $"STU{r.StudentProfileId:D4}",
            PhoneNumber = r.StudentProfile.User.PhoneNumber ?? string.Empty,
            ParentPhone = r.StudentProfile.ParentPhone,
            Status = r.Status,
            AttendedAt = r.AttendedAt,
            Notes = r.Notes,
            HasPaidCurrentMonth = paidStudentIds.Contains(r.StudentProfileId)
        }).OrderBy(s => s.StudentName).ToList();

        var sheet = new SessionSheetResponseDto
        {
            SessionId = session.Id,
            SessionTitle = session.Title,
            GroupId = session.GroupId,
            GroupName = session.Group?.Name ?? string.Empty,
            SessionDate = session.SessionDate,
            TotalStudents = session.Records.Count,
            PresentCount = session.Records.Count(r => r.Status == AttendanceStatus.Present),
            AbsentCount = session.Records.Count(r => r.Status == AttendanceStatus.Absent),
            Students = studentsDto
        };

        return ApiResponse<SessionSheetResponseDto>.SuccessResult(sheet, "تم جلب شيت الحضور بنجاح");
    }

    public async Task<ApiResponse<bool>> UpdateBulkAttendanceAsync(BulkAttendanceUpdateDto dto)
    {
        var session = await _context.AttendanceSessions
            .Include(s => s.Records)
            .FirstOrDefaultAsync(s => s.Id == dto.SessionId);

        if (session == null)
            return ApiResponse<bool>.Failure("SESSION_NOT_FOUND", "جلسة الحضور غير موجودة");

        var recordsMap = session.Records.ToDictionary(r => r.StudentProfileId);

        foreach (var update in dto.Records)
        {
            if (recordsMap.TryGetValue(update.StudentProfileId, out var record))
            {
                record.Status = update.Status;
                if (!string.IsNullOrEmpty(update.Notes))
                {
                    record.Notes = update.Notes;
                }
                if (update.Status == AttendanceStatus.Present && record.AttendedAt == null)
                {
                    record.AttendedAt = DateTime.UtcNow;
                }
            }
        }

        await _context.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResult(true, "تم تحديث سجلات الحضور بنجاح");
    }

    public async Task<ApiResponse<List<AbsentStudentReportDto>>> GetSessionAbsenteesAsync(int sessionId)
    {
        var session = await _context.AttendanceSessions
            .Include(s => s.Records)
                .ThenInclude(r => r.StudentProfile)
                    .ThenInclude(sp => sp.User)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            return ApiResponse<List<AbsentStudentReportDto>>.Failure("SESSION_NOT_FOUND", "جلسة الحضور غير موجودة");

        var absentees = session.Records
            .Where(r => r.Status == AttendanceStatus.Absent)
            .Select(r =>
            {
                var student = r.StudentProfile;
                var rawPhone = student.ParentPhone?.Trim().Replace(" ", "").Replace("-", "") ?? string.Empty;
                var cleanPhone = rawPhone.StartsWith("+") ? rawPhone.Substring(1) : rawPhone;
                if (cleanPhone.StartsWith("0")) cleanPhone = "20" + cleanPhone.Substring(1);
                else if (!cleanPhone.StartsWith("20")) cleanPhone = "20" + cleanPhone;

                var message = $"السلام عليكم ورحمة الله وبركاته، ولي أمر الطالب ({student.User.FullName}).\nنحيط سيادتكم علماً بأن الطالب قد غاب اليوم عن حصة مادة الدراسات الاجتماعية مع مستر حسني إبراهيم ({session.Title}).\nنرجو التواصل معنا للاطمئنان على الطالب ومتابعة ما فاته.";
                var whatsappUrl = $"https://wa.me/{cleanPhone}?text={Uri.EscapeDataString(message)}";

                return new AbsentStudentReportDto
                {
                    StudentProfileId = student.Id,
                    StudentName = student.User.FullName,
                    StudentCode = student.StudentCode ?? $"STU{student.Id:D4}",
                    ParentPhone = student.ParentPhone,
                    WhatsAppReminderUrl = whatsappUrl,
                    SessionTitle = session.Title,
                    SessionDate = session.SessionDate
                };
            }).ToList();

        return ApiResponse<List<AbsentStudentReportDto>>.SuccessResult(absentees, "تم جلب تقرير الطلاب الغائبين وروابط واتساب بنجاح");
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