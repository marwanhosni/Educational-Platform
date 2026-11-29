using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Educational_Platform.Repository.Data.Configurations;

public class LessonExamConfiguration : IEntityTypeConfiguration<LessonExam>
{
    public void Configure(EntityTypeBuilder<LessonExam> builder)
    {
        builder.ToTable("LessonExams");
        builder.Property(e => e.Title).IsRequired().HasMaxLength(150);
        builder.Property(e => e.PassingPercentage).HasColumnType("decimal(5,2)");

        builder.HasMany(e => e.Questions).WithOne(q => q.LessonExam).HasForeignKey(q => q.LessonExamId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Lesson).WithMany().HasForeignKey(e => e.LessonId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ExamQuestionConfiguration : IEntityTypeConfiguration<ExamQuestion>
{
    public void Configure(EntityTypeBuilder<ExamQuestion> builder)
    {
        builder.ToTable("ExamQuestions");
        builder.Property(q => q.QuestionText).IsRequired();
        builder.Property(q => q.OptionA).IsRequired();
        builder.Property(q => q.OptionB).IsRequired();
        builder.Property(q => q.OptionC).IsRequired();
        builder.Property(q => q.OptionD).IsRequired();
        builder.Property(q => q.QuestionImageUrl).HasMaxLength(500);
    }
}

public class StudentExamSubmissionConfiguration : IEntityTypeConfiguration<StudentExamSubmission>
{
    public void Configure(EntityTypeBuilder<StudentExamSubmission> builder)
    {
        builder.ToTable("StudentExamSubmissions");
        builder.Property(s => s.ScorePercentage).HasColumnType("decimal(5,2)");

        builder.HasOne(s => s.StudentProfile).WithMany().HasForeignKey(s => s.StudentProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.LessonExam).WithMany(e => e.Submissions).HasForeignKey(s => s.LessonExamId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new { s.StudentProfileId, s.LessonExamId });
    }
}