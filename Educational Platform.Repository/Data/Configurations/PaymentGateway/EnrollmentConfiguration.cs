using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Educational_Platform.Repository.Data.Configurations;

public class CourseEnrollmentConfiguration : IEntityTypeConfiguration<CourseEnrollment>
{
    public void Configure(EntityTypeBuilder<CourseEnrollment> builder)
    {
        builder.ToTable("CourseEnrollments");
        builder.Property(e => e.PricePaid).HasColumnType("decimal(18,2)");

        builder.HasOne(e => e.StudentProfile).WithMany().HasForeignKey(e => e.StudentProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.StudentProfileId, e.CourseId, e.IsActive });
    }
}

public class StudentLessonAccessConfiguration : IEntityTypeConfiguration<StudentLessonAccess>
{
    public void Configure(EntityTypeBuilder<StudentLessonAccess> builder)
    {
        builder.ToTable("StudentLessonAccesses");
        builder.Property(a => a.ExamScorePercentage).HasColumnType("decimal(5,2)");

        builder.HasOne(a => a.StudentProfile).WithMany().HasForeignKey(a => a.StudentProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Lesson).WithMany().HasForeignKey(a => a.LessonId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.CourseEnrollment).WithMany().HasForeignKey(a => a.CourseEnrollmentId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => new { a.StudentProfileId, a.LessonId }).IsUnique();
    }
}