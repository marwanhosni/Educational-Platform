using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Educational_Platform.Repository.Data.Configurations;

public class AttendanceSessionConfiguration : IEntityTypeConfiguration<AttendanceSession>
{
    public void Configure(EntityTypeBuilder<AttendanceSession> builder)
    {
        builder.ToTable("AttendanceSessions");

        builder.Property(s => s.Title).IsRequired().HasMaxLength(200);
        builder.Property(s => s.CreatedById).HasMaxLength(450);

        builder.HasOne(s => s.Group)
               .WithMany()
               .HasForeignKey(s => s.GroupId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Records)
               .WithOne(r => r.AttendanceSession)
               .HasForeignKey(r => r.AttendanceSessionId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.GroupId, s.SessionDate });
    }
}

public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.ToTable("AttendanceRecords");

        builder.Property(r => r.Notes).HasMaxLength(500);
        builder.Property(r => r.ScannedById).HasMaxLength(450);

        builder.HasOne(r => r.StudentProfile)
               .WithMany()
               .HasForeignKey(r => r.StudentProfileId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => new { r.AttendanceSessionId, r.StudentProfileId }).IsUnique();
    }
}