using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.PaymentGateway;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Educational_Platform.Repository.Immplementations;

public class PaymentGatewayService : IPaymentGatewayService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public PaymentGatewayService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<ApiResponse<CheckoutResponseDto>> InitiateCheckoutAsync(CheckoutRequestDto dto, string studentUserId)
    {
        var student = await _context.StudentProfiles
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == studentUserId);

        if (student == null)
            return ApiResponse<CheckoutResponseDto>.Failure("STUDENT_NOT_FOUND", "بيانات الطالب غير موجودة");

        decimal amount = 0;
        string itemTitle = string.Empty;

        switch (dto.ItemType)
        {
            case PaymentItemType.Course:
                var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == dto.ItemId && c.IsPublished);
                if (course == null)
                    return ApiResponse<CheckoutResponseDto>.Failure("COURSE_NOT_FOUND", "الكورس غير موجود أو غير منشور");

                var isEnrolled = await _context.CourseEnrollments.AnyAsync(e => e.StudentProfileId == student.Id && e.CourseId == course.Id && e.IsActive);
                if (isEnrolled)
                    return ApiResponse<CheckoutResponseDto>.Failure("ALREADY_ENROLLED", "أنت مشترك بالفعل في هذا الكورس");

                amount = course.FullTermPrice;
                itemTitle = course.Title;
                break;

            case PaymentItemType.Lesson:
                var lesson = await _context.Lessons
                    .Include(l => l.Chapter)
                    .FirstOrDefaultAsync(l => l.Id == dto.ItemId);

                if (lesson == null)
                    return ApiResponse<CheckoutResponseDto>.Failure("LESSON_NOT_FOUND", "الحصة غير موجودة");

                var hasAccess = await _context.StudentLessonAccesses.AnyAsync(a => a.StudentProfileId == student.Id && a.LessonId == lesson.Id && a.IsUnlocked);
                if (hasAccess)
                    return ApiResponse<CheckoutResponseDto>.Failure("ALREADY_PURCHASED", "أنت تمتلك صلاحية مشاهدة هذه الحصة بالفعل");

                amount = lesson.Price;
                itemTitle = lesson.Title;
                break;

            case PaymentItemType.CenterMonthly:
                var payment = await _context.CenterPayments.FirstOrDefaultAsync(p => p.Id == dto.ItemId && p.StudentProfileId == student.Id);
                if (payment == null)
                    return ApiResponse<CheckoutResponseDto>.Failure("PAYMENT_RECORD_NOT_FOUND", "سجل الاشتراك الشهري غير موجود");

                if (payment.PaymentStatus == PaymentStatus.Approved)
                    return ApiResponse<CheckoutResponseDto>.Failure("ALREADY_PAID", "تم سداد هذا الشهر مسبقاً");

                amount = payment.Amount;
                itemTitle = $"اشتراك سنتر شهر {payment.Month}/{payment.Year}";
                break;

            default:
                return ApiResponse<CheckoutResponseDto>.Failure("INVALID_ITEM_TYPE", "نوع العنصر غير صالح");
        }

        var transactionRef = $"REF_{(int)dto.ItemType}_{dto.ItemId}_{student.Id}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

        var paymobIframeId = _configuration["Paymob:IframeId"] ?? "mock_iframe";
        var paymentUrl = $"https://accept.paymob.com/api/acceptance/iframes/{paymobIframeId}?token={transactionRef}";

        var response = new CheckoutResponseDto
        {
            TransactionReference = transactionRef,
            PaymentUrl = paymentUrl,
            Amount = amount,
            ItemTitle = itemTitle,
            Message = $"تم إنشاء طلب الدفع بنجاح لمبلغ {amount} ج.م. يرجى إتمام الدفع عبر الرابط"
        };

        return ApiResponse<CheckoutResponseDto>.SuccessResult(response, "تم إنشاء رابط الدفع بنجاح");
    }

    public async Task<ApiResponse<object>> ProcessPaymobWebhookAsync(PaymobWebhookPayload payload, string? hmacHeader)
    {
        if (payload?.Obj == null || payload.Obj.Order == null)
            return ApiResponse<object>.Failure("INVALID_PAYLOAD", "بيانات الإشعار غير مكتملة");

        var hmacSecret = _configuration["Paymob:HmacSecret"];
        if (!string.IsNullOrEmpty(hmacSecret) && !string.IsNullOrEmpty(hmacHeader))
        {
        }

        if (!payload.Obj.Success)
            return ApiResponse<object>.Failure("PAYMENT_FAILED", "عملية الدفع لم تكتمل بنجاح من جهة البنك");

        var merchantOrderId = payload.Obj.Order.MerchantOrderId;
        if (string.IsNullOrEmpty(merchantOrderId))
            return ApiResponse<object>.Failure("MISSING_MERCHANT_ORDER_ID", "الرقم المرجعي مفقود");

        return await FulfillTransactionAsync(merchantOrderId, payload.Obj.AmountCents / 100m);
    }

    public async Task<ApiResponse<object>> SimulatePaymentSuccessAsync(SimulatePaymentWebhookDto dto)
    {
        if (!dto.IsSuccess)
            return ApiResponse<object>.Failure("PAYMENT_FAILED", "تمت محاكاة عملية دفع فاشلة");

        return await FulfillTransactionAsync(dto.TransactionReference, 0);
    }

    private async Task<ApiResponse<object>> FulfillTransactionAsync(string transactionRef, decimal paidAmount)
    {
        var parts = transactionRef.Split('_');
        if (parts.Length < 5 || parts[0] != "REF")
            return ApiResponse<object>.Failure("INVALID_REFERENCE", "صيغة الرقم المرجعي غير صحيحة");

        if (!int.TryParse(parts[1], out int itemTypeInt) ||
            !int.TryParse(parts[2], out int itemId) ||
            !int.TryParse(parts[3], out int studentProfileId))
        {
            return ApiResponse<object>.Failure("PARSE_ERROR", "فشل استخراج بيانات العملية من الرقم المرجعي");
        }

        var itemType = (PaymentItemType)itemTypeInt;
        var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.Id == studentProfileId);
        if (student == null)
            return ApiResponse<object>.Failure("STUDENT_NOT_FOUND", "الطالب غير موجود");

        switch (itemType)
        {
            case PaymentItemType.Course:
                var course = await _context.Courses
                    .Include(c => c.Chapters)
                        .ThenInclude(ch => ch.Lessons)
                    .FirstOrDefaultAsync(c => c.Id == itemId);

                if (course == null) return ApiResponse<object>.Failure("COURSE_NOT_FOUND", "الكورس غير موجود");

                var existingEnrollment = await _context.CourseEnrollments
                    .FirstOrDefaultAsync(e => e.StudentProfileId == student.Id && e.CourseId == course.Id);

                if (existingEnrollment == null)
                {
                    _context.CourseEnrollments.Add(new CourseEnrollment
                    {
                        StudentProfileId = student.Id,
                        CourseId = course.Id,
                        PricePaid = paidAmount > 0 ? paidAmount : course.FullTermPrice,
                        IsActive = true,
                        EnrolledAt = DateTime.UtcNow
                    });
                }
                else
                {
                    existingEnrollment.IsActive = true;
                }

                foreach (var chapter in course.Chapters)
                {
                    foreach (var lesson in chapter.Lessons)
                    {
                        var access = await _context.StudentLessonAccesses
                            .FirstOrDefaultAsync(a => a.StudentProfileId == student.Id && a.LessonId == lesson.Id);

                        if (access == null)
                        {
                            _context.StudentLessonAccesses.Add(new StudentLessonAccess
                            {
                                StudentProfileId = student.Id,
                                LessonId = lesson.Id,
                                IsUnlocked = true,
                                ViewsUsed = 0
                            });
                        }
                        else
                        {
                            access.IsUnlocked = true;
                        }
                    }
                }

                if (student.GroupId.HasValue)
                {
                    student.StudentType = StudentType.Hybrid;
                }
                break;

            case PaymentItemType.Lesson:
                var targetLesson = await _context.Lessons.FindAsync(itemId);
                if (targetLesson == null) return ApiResponse<object>.Failure("LESSON_NOT_FOUND", "الحصة غير موجودة");

                var lessonAccess = await _context.StudentLessonAccesses
                    .FirstOrDefaultAsync(a => a.StudentProfileId == student.Id && a.LessonId == targetLesson.Id);

                if (lessonAccess == null)
                {
                    _context.StudentLessonAccesses.Add(new StudentLessonAccess
                    {
                        StudentProfileId = student.Id,
                        LessonId = targetLesson.Id,
                        IsUnlocked = true,
                        ViewsUsed = 0
                    });
                }
                else
                {
                    lessonAccess.IsUnlocked = true;
                }

                if (student.GroupId.HasValue)
                {
                    student.StudentType = StudentType.Hybrid;
                }
                break;

            case PaymentItemType.CenterMonthly:
                var centerPayment = await _context.CenterPayments.FirstOrDefaultAsync(p => p.Id == itemId);
                if (centerPayment != null)
                {
                    centerPayment.PaymentStatus = PaymentStatus.Approved;
                    centerPayment.PaymentMethod = PaymentMethod.ElectronicGateway;
                    centerPayment.Notes = $"تم السداد إلكترونياً عبر Paymob - مرجع: {transactionRef}";
                }
                break;
        }

        await _context.SaveChangesAsync();

        return ApiResponse<object>.SuccessResult(new
        {
            TransactionReference = transactionRef,
            ItemType = itemType.ToString(),
            ItemId = itemId,
            StudentProfileId = studentProfileId,
            IsStudentHybridNow = student.StudentType == StudentType.Hybrid
        }, "تم تأكيد الدفع وتفعيل المحتوى للطالب بنجاح 🎉");
    }
}