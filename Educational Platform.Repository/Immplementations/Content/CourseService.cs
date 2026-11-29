using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.Content;
using Educational_Platform.Core.Entities;
using Educational_Platform.Core.EnumGrade;
using Educational_Platform.Core.Interface;
using Educational_Platform.Repository.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Educational_Platform.Repository.Immplementations;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;
    private readonly IFileService _fileService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CourseService(AppDbContext context, IFileService fileService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _fileService = fileService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ApiResponse<CourseResponseDto>> CreateCourseAsync(CreateCourseDto dto)
    {
        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Grade = dto.Grade,
            Term = dto.Term,
            FullTermPrice = dto.FullTermPrice,
            CoverImageUrl = dto.CoverImageUrl
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return ApiResponse<CourseResponseDto>.SuccessResult(MapCourseToDto(course), "تم إنشاء الكورس بنجاح");
    }

    public async Task<ApiResponse<ChapterDto>> CreateChapterAsync(CreateChapterDto dto)
    {
        var chapter = new Chapter
        {
            CourseId = dto.CourseId,
            Title = dto.Title,
            OrderIndex = dto.OrderIndex
        };

        _context.Chapters.Add(chapter);
        await _context.SaveChangesAsync();

        return ApiResponse<ChapterDto>.SuccessResult(new ChapterDto
        {
            Id = chapter.Id,
            CourseId = chapter.CourseId,
            Title = chapter.Title,
            OrderIndex = chapter.OrderIndex
        }, "تمت إضافة الوحدة بنجاح");
    }

    public async Task<ApiResponse<LessonDto>> CreateLessonAsync(CreateLessonDto dto)
    {
        var lesson = new Lesson
        {
            ChapterId = dto.ChapterId,
            Title = dto.Title,
            Description = dto.Description,
            OrderIndex = dto.OrderIndex,
            Price = dto.Price,
            IsFreePreview = dto.IsFreePreview,
            MaxViews = dto.MaxViews,
            PrerequisiteLessonId = dto.PrerequisiteLessonId,
            MinPassingPercentage = dto.MinPassingPercentage
        };

        _context.Lessons.Add(lesson);
        await _context.SaveChangesAsync();

        return ApiResponse<LessonDto>.SuccessResult(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Description = lesson.Description,
            OrderIndex = lesson.OrderIndex,
            Price = lesson.Price,
            IsFreePreview = lesson.IsFreePreview,
            MaxViews = lesson.MaxViews,
            IsUnlocked = true
        }, "تمت إضافة الحصة بنجاح");
    }

    public async Task<ApiResponse<VideoDto>> AddVideoToLessonAsync(CreateVideoDto dto)
    {
        var video = new LessonVideo
        {
            LessonId = dto.LessonId,
            Title = dto.Title,
            VideoUrl = dto.VideoUrl,
            Provider = dto.Provider,
            DurationMinutes = dto.DurationMinutes,
            OrderIndex = dto.OrderIndex
        };

        _context.LessonVideos.Add(video);
        await _context.SaveChangesAsync();

        return ApiResponse<VideoDto>.SuccessResult(new VideoDto
        {
            Id = video.Id,
            Title = video.Title,
            VideoUrl = video.VideoUrl,
            Provider = video.Provider,
            DurationMinutes = video.DurationMinutes
        }, "تمت إضافة الفيديو للحصة بنجاح");
    }

    public async Task<ApiResponse<AttachmentDto>> AddAttachmentToLessonAsync(int lessonId, string title, Stream fileStream, string fileName)
    {
        var path = await _fileService.SaveFileAsync(fileStream, fileName, "uploads/attachments");
        var fullUrl = BuildFullUrl(path);

        var attachment = new LessonAttachment
        {
            LessonId = lessonId,
            Title = title,
            FileUrl = fullUrl ?? path,
            FileExtension = Path.GetExtension(fileName),
            FileSizeBytes = fileStream.Length
        };

        _context.LessonAttachments.Add(attachment);
        await _context.SaveChangesAsync();

        return ApiResponse<AttachmentDto>.SuccessResult(new AttachmentDto
        {
            Id = attachment.Id,
            Title = attachment.Title,
            FileUrl = attachment.FileUrl,
            FileExtension = attachment.FileExtension,
            FileSizeBytes = attachment.FileSizeBytes
        }, "تم رفع المذكرة بنجاح");
    }

    public async Task<ApiResponse<List<CourseResponseDto>>> GetCoursesAsync(Grade? grade, string? studentUserId)
    {
        var query = _context.Courses.AsNoTracking().Where(c => c.IsPublished);
        if (grade.HasValue) query = query.Where(c => c.Grade == grade.Value);

        var courses = await query.Include(c => c.Chapters).ThenInclude(ch => ch.Lessons).ToListAsync();

        // To Known What Courses That The Student Has Been Bought
        var enrolledCourseIds = new List<int>();
        if (!string.IsNullOrEmpty(studentUserId))
        {
            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == studentUserId);
            if (student != null)
            {
                enrolledCourseIds = await _context.CourseEnrollments
                    .Where(e => e.StudentProfileId == student.Id && e.IsActive)
                    .Select(e => e.CourseId)
                    .ToListAsync();
            }
        }

        var dtos = courses.Select(c =>
        {
            var dto = MapCourseToDto(c);
            dto.IsEnrolled = enrolledCourseIds.Contains(c.Id);
            return dto;
        }).ToList();

        return ApiResponse<List<CourseResponseDto>>.SuccessResult(dtos);
    }

    public async Task<ApiResponse<List<ChapterDto>>> GetCourseSyllabusAsync(int courseId, string? studentUserId)
    {
        var course = await _context.Courses
            .Include(c => c.Chapters.OrderBy(ch => ch.OrderIndex))
                .ThenInclude(ch => ch.Lessons.OrderBy(l => l.OrderIndex))
                    .ThenInclude(l => l.Videos)
            .Include(c => c.Chapters)
                .ThenInclude(ch => ch.Lessons)
                    .ThenInclude(l => l.Attachments)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null) return ApiResponse<List<ChapterDto>>.Failure("NOT_FOUND", "الكورس غير موجود");

        StudentProfile? student = null;
        bool isFullTermEnrolled = false;
        var unlockedLessonIds = new List<int>();
        var userViews = new Dictionary<int, int>();

        if (!string.IsNullOrEmpty(studentUserId))
        {
            student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == studentUserId);
            if (student != null)
            {
                isFullTermEnrolled = await _context.CourseEnrollments.AnyAsync(e => e.StudentProfileId == student.Id && e.CourseId == courseId && e.IsActive);
                var accesses = await _context.StudentLessonAccesses.Where(a => a.StudentProfileId == student.Id).ToListAsync();
                unlockedLessonIds = accesses.Where(a => a.IsUnlocked).Select(a => a.LessonId).ToList();
                userViews = accesses.ToDictionary(a => a.LessonId, a => a.ViewsUsed);
            }
        }

        var chaptersDto = new List<ChapterDto>();
        foreach (var ch in course.Chapters)
        {
            var chDto = new ChapterDto { Id = ch.Id, Title = ch.Title, OrderIndex = ch.OrderIndex };
            foreach (var l in ch.Lessons)
            {
                var lDto = new LessonDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    Description = l.Description,
                    OrderIndex = l.OrderIndex,
                    Price = l.Price,
                    IsFreePreview = l.IsFreePreview,
                    MaxViews = l.MaxViews,
                    ViewsUsed = userViews.GetValueOrDefault(l.Id, 0),
                    Attachments = l.Attachments.Select(a => new AttachmentDto { Id = a.Id, Title = a.Title, FileUrl = a.FileUrl, FileExtension = a.FileExtension }).ToList()
                };

                if (l.IsFreePreview)
                {
                    lDto.IsUnlocked = true;
                }
                else if (isFullTermEnrolled || unlockedLessonIds.Contains(l.Id))
                {
                    if (l.PrerequisiteLessonId.HasValue && student != null)
                    {
                        var hasPassedPrereq = await _context.StudentExamSubmissions
                            .AnyAsync(s => s.StudentProfileId == student.Id &&
                                           s.LessonExam.LessonId == l.PrerequisiteLessonId.Value &&
                                           s.IsPassed);
                        if (!hasPassedPrereq)
                        {
                            lDto.IsUnlocked = false;
                            lDto.LockReason = "الحصة مقفولة: يجب اجتياز امتحان الحصة السابقة بنسبة 60% على الأقل";
                        }
                        else
                        {
                            lDto.IsUnlocked = true; 
                        }
                    }
                    else
                    {
                        lDto.IsUnlocked = true;
                    }
                }
                else
                {
                    lDto.IsUnlocked = false;
                    lDto.LockReason = "الحصة مدفوعة: يرجى شراء الحصة أو الاشتراك في الترم";
                }

                if (lDto.IsUnlocked)
                {
                    lDto.Videos = l.Videos.Select(v => new VideoDto { Id = v.Id, Title = v.Title, VideoUrl = v.VideoUrl, Provider = v.Provider, DurationMinutes = v.DurationMinutes }).ToList();
                }

                chDto.Lessons.Add(lDto);
            }
            chaptersDto.Add(chDto);
        }

        return ApiResponse<List<ChapterDto>>.SuccessResult(chaptersDto);
    }

    public async Task<ApiResponse<LessonDto>> WatchLessonAsync(int lessonId, string studentUserId)
    {
        var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == studentUserId);
        if (student == null) return ApiResponse<LessonDto>.Failure("NOT_FOUND", "الطالب غير موجود");

        var lesson = await _context.Lessons.Include(l => l.Videos).Include(l => l.Attachments).FirstOrDefaultAsync(l => l.Id == lessonId);
        if (lesson == null) return ApiResponse<LessonDto>.Failure("NOT_FOUND", "الحصة غير موجودة");

        if (!lesson.IsFreePreview)
        {
            var isCourseEnrolled = await _context.CourseEnrollments.AnyAsync(e => e.StudentProfileId == student.Id && e.IsActive && e.Course.Chapters.Any(ch => ch.Lessons.Any(l => l.Id == lessonId)));
            var access = await _context.StudentLessonAccesses.FirstOrDefaultAsync(a => a.StudentProfileId == student.Id && a.LessonId == lessonId);

            if (!isCourseEnrolled && (access == null || !access.IsUnlocked))
            {
                return ApiResponse<LessonDto>.Failure("LOCKED", "هذه الحصة مقفولة. يرجى الاشتراك أولاً");
            }

            if (access == null)
            {
                access = new StudentLessonAccess { StudentProfileId = student.Id, LessonId = lessonId, IsUnlocked = true, ViewsUsed = 1, LastViewedAt = DateTime.UtcNow };
                _context.StudentLessonAccesses.Add(access);
            }
            else
            {
                if (access.ViewsUsed >= lesson.MaxViews)
                {
                    return ApiResponse<LessonDto>.Failure("MAX_VIEWS_REACHED", $"لقد استنفدت الحد الأقصى لمشاهدة هذا الدرس ({lesson.MaxViews}/{lesson.MaxViews}). تواصل مع الإدارة");
                }
                access.ViewsUsed++;
                access.LastViewedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
        }

        return ApiResponse<LessonDto>.SuccessResult(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Description = lesson.Description,
            IsUnlocked = true,
            Videos = lesson.Videos.Select(v => new VideoDto { Id = v.Id, Title = v.Title, VideoUrl = v.VideoUrl, Provider = v.Provider, DurationMinutes = v.DurationMinutes }).ToList(),
            Attachments = lesson.Attachments.Select(a => new AttachmentDto { Id = a.Id, Title = a.Title, FileUrl = a.FileUrl, FileExtension = a.FileExtension }).ToList()
        }, "تم فتح الحصة بنجاح واستخدام مشاهدة واحدة");
    }

    private static CourseResponseDto MapCourseToDto(Course c) => new()
    {
        Id = c.Id,
        Title = c.Title,
        Description = c.Description,
        Grade = c.Grade,
        GradeArabic = GetGradeArabic(c.Grade),
        Term = c.Term,
        FullTermPrice = c.FullTermPrice,
        CoverImageUrl = c.CoverImageUrl,
        ChaptersCount = c.Chapters?.Count ?? 0,
        LessonsCount = c.Chapters?.Sum(ch => ch.Lessons?.Count ?? 0) ?? 0
    };

    private string? BuildFullUrl(string? path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
        var req = _httpContextAccessor.HttpContext?.Request;
        return req != null ? $"{req.Scheme}://{req.Host}{path}" : path;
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