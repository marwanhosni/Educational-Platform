using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Educational_Platform.Repository.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");
        builder.Property(c => c.Title).IsRequired().HasMaxLength(150);
        builder.Property(c => c.FullTermPrice).HasColumnType("decimal(18,2)");
        builder.Property(c => c.CoverImageUrl).HasMaxLength(500);

        builder.HasMany(c => c.Chapters)
               .WithOne(ch => ch.Course)
               .HasForeignKey(ch => ch.CourseId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new { c.Grade, c.Term, c.IsPublished });
    }
}

public class ChapterConfiguration : IEntityTypeConfiguration<Chapter>
{
    public void Configure(EntityTypeBuilder<Chapter> builder)
    {
        builder.ToTable("Chapters");
        builder.Property(ch => ch.Title).IsRequired().HasMaxLength(150);

        builder.HasMany(ch => ch.Lessons)
               .WithOne(l => l.Chapter)
               .HasForeignKey(l => l.ChapterId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Lessons");
        builder.Property(l => l.Title).IsRequired().HasMaxLength(150);
        builder.Property(l => l.Price).HasColumnType("decimal(18,2)");
        builder.Property(l => l.MinPassingPercentage).HasColumnType("decimal(5,2)");

        builder.HasOne(l => l.PrerequisiteLesson)
               .WithMany()
               .HasForeignKey(l => l.PrerequisiteLessonId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.Videos).WithOne(v => v.Lesson).HasForeignKey(v => v.LessonId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(l => l.Attachments).WithOne(a => a.Lesson).HasForeignKey(a => a.LessonId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class LessonVideoConfiguration : IEntityTypeConfiguration<LessonVideo>
{
    public void Configure(EntityTypeBuilder<LessonVideo> builder)
    {
        builder.ToTable("LessonVideos");
        builder.Property(v => v.Title).IsRequired().HasMaxLength(150);
        builder.Property(v => v.VideoUrl).IsRequired().HasMaxLength(500);
    }
}

public class LessonAttachmentConfiguration : IEntityTypeConfiguration<LessonAttachment>
{
    public void Configure(EntityTypeBuilder<LessonAttachment> builder)
    {
        builder.ToTable("LessonAttachments");
        builder.Property(a => a.Title).IsRequired().HasMaxLength(150);
        builder.Property(a => a.FileUrl).IsRequired().HasMaxLength(500);
    }
}