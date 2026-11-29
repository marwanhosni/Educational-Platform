using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Payments;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Educational_Platform.Repository.Immplementations;

public class CenterPaymentService : ICenterPaymentService
{
    private readonly AppDbContext _context;
    private readonly IFileService _fileService;
    private readonly IAuditService _auditService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CenterPaymentService(
        AppDbContext context,
        IFileService fileService,
        IAuditService auditService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _fileService = fileService;
        _auditService = auditService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ApiResponse<CenterPaymentResponseDto>> RecordCashPaymentAsync(RecordCashPaymentDto dto, string secretaryUserId)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.Id == dto.StudentProfileId);

        if (student == null || student.Group == null)
        {
            return ApiResponse<CenterPaymentResponseDto>.Failure("STUDENT_NOT_FOUND", "الطالب غير موجود أو غير مسكن في مجموعة");
        }

        var existingPayment = await _context.CenterPayments
            .FirstOrDefaultAsync(p => p.StudentProfileId == dto.StudentProfileId && p.Month == dto.Month && p.Year == dto.Year && p.PaymentStatus == PaymentStatus.Approved);

        if (existingPayment != null)
        {
            return ApiResponse<CenterPaymentResponseDto>.Failure("ALREADY_PAID", $"الطالب سدد اشتراك شهر {dto.Month}/{dto.Year} بالفعل");
        }

        var amount = dto.CustomAmount ?? GetExpectedMonthlyFee(student.Grade);

        var payment = new CenterPayment
        {
            StudentProfileId = student.Id,
            GroupId = student.GroupId!.Value,
            Month = dto.Month,
            Year = dto.Year,
            Amount = amount,
            PaymentMethod = PaymentMethod.Cash,
            PaymentStatus = PaymentStatus.Approved,
            ApprovedById = secretaryUserId,
            ApprovedAt = DateTime.UtcNow,
            Notes = dto.Notes
        };

        _context.CenterPayments.Add(payment);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("RecordCashPayment", "CenterPayment", payment.Id.ToString(), $"تم تسجيل سداد كاش بمبلغ {amount} ج لشهر {dto.Month}/{dto.Year} للطالب {student.User.FullName}");

        return ApiResponse<CenterPaymentResponseDto>.SuccessResult(MapToDto(payment, student, student.Group), "تم تسجيل السداد الكاش بنجاح");
    }

    public async Task<ApiResponse<CenterPaymentResponseDto>> SubmitReceiptPaymentAsync(
        string userId, int month, int year, PaymentMethod method, Stream receiptStream, string originalFileName, string? transactionRef)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null || student.Group == null)
        {
            return ApiResponse<CenterPaymentResponseDto>.Failure("STUDENT_NOT_FOUND", "حساب الطالب غير موجود أو غير مسكن في مجموعة");
        }

        var existing = await _context.CenterPayments
            .FirstOrDefaultAsync(p => p.StudentProfileId == student.Id && p.Month == month && p.Year == year);

        if (existing != null && existing.PaymentStatus == PaymentStatus.Approved)
        {
            return ApiResponse<CenterPaymentResponseDto>.Failure("ALREADY_PAID", "لقد تم اعتماد سداد هذا الشهر مسبقاً");
        }

        if (existing != null && existing.PaymentStatus == PaymentStatus.Pending)
        {
            return ApiResponse<CenterPaymentResponseDto>.Failure("PENDING_EXISTS", "يوجد إيصال قيد المراجعة بالفعل لهذا الشهر");
        }

        var receiptPath = await _fileService.SaveFileAsync(receiptStream, originalFileName, "uploads/receipts");

        var amount = GetExpectedMonthlyFee(student.Grade);

        var payment = new CenterPayment
        {
            StudentProfileId = student.Id,
            GroupId = student.GroupId!.Value,
            Month = month,
            Year = year,
            Amount = amount,
            PaymentMethod = method,
            PaymentStatus = PaymentStatus.Pending,
            ReceiptUrl = receiptPath,
            TransactionReference = transactionRef
        };

        _context.CenterPayments.Add(payment);
        await _context.SaveChangesAsync();

        return ApiResponse<CenterPaymentResponseDto>.SuccessResult(MapToDto(payment, student, student.Group), "تم إرسال الإيصال بنجاح وهو قيد مراجعة السكرتيرة");
    }

    public async Task<ApiResponse<List<CenterPaymentResponseDto>>> GetPendingReceiptsAsync(int? groupId)
    {
        var query = _context.CenterPayments
            .Include(p => p.StudentProfile).ThenInclude(s => s.User)
            .Include(p => p.Group)
            .Where(p => p.PaymentStatus == PaymentStatus.Pending);

        if (groupId.HasValue)
        {
            query = query.Where(p => p.GroupId == groupId.Value);
        }

        var list = await query.OrderBy(p => p.CreatedAt).ToListAsync();

        var dtos = list.Select(p => MapToDto(p, p.StudentProfile, p.Group)).ToList();
        return ApiResponse<List<CenterPaymentResponseDto>>.SuccessResult(dtos, "تم جلب الإيصالات المعلقة بنجاح");
    }

    public async Task<ApiResponse<CenterPaymentResponseDto>> ApprovePaymentAsync(int paymentId, string secretaryUserId)
    {
        var payment = await _context.CenterPayments
            .Include(p => p.StudentProfile).ThenInclude(s => s.User)
            .Include(p => p.Group)
            .FirstOrDefaultAsync(p => p.Id == paymentId);

        if (payment == null)
        {
            return ApiResponse<CenterPaymentResponseDto>.Failure("NOT_FOUND", "سجل الدفعة غير موجود");
        }

        payment.PaymentStatus = PaymentStatus.Approved;
        payment.ApprovedById = secretaryUserId;
        payment.ApprovedAt = DateTime.UtcNow;
        payment.RejectReason = null;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("ApprovePayment", "CenterPayment", payment.Id.ToString(), $"تم اعتماد سداد اشتراك شهر {payment.Month}/{payment.Year} للطالب {payment.StudentProfile.User.FullName}");

        return ApiResponse<CenterPaymentResponseDto>.SuccessResult(MapToDto(payment, payment.StudentProfile, payment.Group), "تم اعتماد الدفعة بنجاح");
    }

    public async Task<ApiResponse<CenterPaymentResponseDto>> RejectPaymentAsync(int paymentId, string secretaryUserId, string reason)
    {
        var payment = await _context.CenterPayments
            .Include(p => p.StudentProfile).ThenInclude(s => s.User)
            .Include(p => p.Group)
            .FirstOrDefaultAsync(p => p.Id == paymentId);

        if (payment == null)
        {
            return ApiResponse<CenterPaymentResponseDto>.Failure("NOT_FOUND", "سجل الدفعة غير موجود");
        }

        payment.PaymentStatus = PaymentStatus.Rejected;
        payment.ApprovedById = secretaryUserId;
        payment.ApprovedAt = DateTime.UtcNow;
        payment.RejectReason = reason;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("RejectPayment", "CenterPayment", payment.Id.ToString(), $"تم رفض إيصال شهر {payment.Month}/{payment.Year} للطالب {payment.StudentProfile.User.FullName}. السبب: {reason}");

        return ApiResponse<CenterPaymentResponseDto>.SuccessResult(MapToDto(payment, payment.StudentProfile, payment.Group), "تم رفض الإيصال وتوضيح السبب للطالب");
    }

    public async Task<ApiResponse<List<UnpaidStudentDto>>> GetUnpaidStudentsAsync(int? groupId, int month, int year)
    {
        var studentsQuery = _context.StudentProfiles
            .Include(s => s.User)
            .Include(s => s.Group)
            .Where(s => s.Status == StudentStatus.Approved && s.GroupId != null);

        if (groupId.HasValue)
        {
            studentsQuery = studentsQuery.Where(s => s.GroupId == groupId.Value);
        }

        var students = await studentsQuery.ToListAsync();

        var paidStudentIds = await _context.CenterPayments
            .Where(p => p.Month == month && p.Year == year && p.PaymentStatus == PaymentStatus.Approved)
            .Select(p => p.StudentProfileId)
            .Distinct()
            .ToListAsync();

        var unpaidStudents = students
            .Where(s => !paidStudentIds.Contains(s.Id))
            .Select(s =>
            {
                var expected = GetExpectedMonthlyFee(s.Grade);
                var cleanPhone = s.ParentPhone.Trim().TrimStart('+').TrimStart('0');
                var message = $"مرحباً بحضرتك ولي أمر الطالب {s.User.FullName}، نود تذكيركم بلطف بسداد اشتراك شهر {month} بمبلغ {expected} ج لدى مستر حسني إبراهيم. شكراً لتعاونكم.";
                var waLink = $"https://wa.me/20{cleanPhone}?text={Uri.EscapeDataString(message)}";

                return new UnpaidStudentDto
                {
                    StudentProfileId = s.Id,
                    StudentName = s.User.FullName,
                    StudentPhone = s.User.PhoneNumber ?? string.Empty,
                    ParentPhone = s.ParentPhone,
                    GroupId = s.GroupId!.Value,
                    GroupName = s.Group!.Name,
                    Grade = s.Grade,
                    GradeArabic = GetGradeArabic(s.Grade),
                    Month = month,
                    Year = year,
                    ExpectedAmount = expected,
                    WhatsAppDirectLink = waLink
                };
            })
            .OrderBy(u => u.GroupName).ThenBy(u => u.StudentName)
            .ToList();

        return ApiResponse<List<UnpaidStudentDto>>.SuccessResult(unpaidStudents, $"تم جلب كشف الطلاب غير الدافعين لشهر {month}/{year} (العدد: {unpaidStudents.Count})");
    }

    public async Task<ApiResponse<List<CenterPaymentResponseDto>>> GetMyPaymentsHistoryAsync(string userId)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return ApiResponse<List<CenterPaymentResponseDto>>.Failure("NOT_FOUND", "حساب الطالب غير موجود");
        }

        var payments = await _context.CenterPayments
            .Include(p => p.ApprovedBy)
            .Where(p => p.StudentProfileId == student.Id)
            .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
            .ToListAsync();

        var dtos = payments.Select(p => MapToDto(p, student, student.Group!)).ToList();
        return ApiResponse<List<CenterPaymentResponseDto>>.SuccessResult(dtos, "تم جلب سجل المدفوعات بنجاح");
    }

    public static decimal GetExpectedMonthlyFee(Grade grade) => grade switch
    {
        Grade.Prep1 => 300m,
        Grade.Prep2 => 350m,
        Grade.Prep3 => 400m,
        Grade.Secondary1 => 450m,
        Grade.Secondary2 => 500m,
        Grade.Secondary3 => 550m,
        _ => 300m
    };

    private CenterPaymentResponseDto MapToDto(CenterPayment p, StudentProfile s, Group g) => new()
    {
        Id = p.Id,
        StudentProfileId = s.Id,
        StudentName = s.User.FullName,
        StudentPhone = s.User.PhoneNumber ?? string.Empty,
        ParentPhone = s.ParentPhone,
        GroupId = g.Id,
        GroupName = g.Name,
        Grade = s.Grade,
        GradeArabic = GetGradeArabic(s.Grade),
        Month = p.Month,
        Year = p.Year,
        Amount = p.Amount,
        PaymentMethod = p.PaymentMethod,
        PaymentMethodArabic = GetPaymentMethodArabic(p.PaymentMethod),
        PaymentStatus = p.PaymentStatus,
        PaymentStatusArabic = GetPaymentStatusArabic(p.PaymentStatus),
        ReceiptUrl = BuildFullUrl(p.ReceiptUrl), 
        TransactionReference = p.TransactionReference,
        ApprovedByName = p.ApprovedBy?.FullName,
        ApprovedAt = p.ApprovedAt,
        RejectReason = p.RejectReason,
        Notes = p.Notes,
        CreatedAt = p.CreatedAt
    };

    
    private string? BuildFullUrl(string? relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return null;
        if (relativePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            relativePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return relativePath;

        var request = _httpContextAccessor.HttpContext?.Request;
        return request != null ? $"{request.Scheme}://{request.Host}{relativePath}" : relativePath;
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

    private static string GetPaymentMethodArabic(PaymentMethod method) => method switch
    {
        PaymentMethod.Cash => "كاش في السنتر",
        PaymentMethod.VodafoneCash => "فودافون كاش",
        PaymentMethod.InstaPay => "إنستاباي",
        PaymentMethod.ElectronicGateway => "دفع إلكتروني",
        _ => method.ToString()
    };

    private static string GetPaymentStatusArabic(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "قيد المراجعة",
        PaymentStatus.Approved => "تم الاعتماد",
        PaymentStatus.Rejected => "مرفوض",
        _ => status.ToString()
    };
}
