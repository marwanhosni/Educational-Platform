using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Repository.Data.Configurations;

public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.ToTable("StudentProfiles");

        builder.Property(s => s.ParentPhone)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(s => s.RejectReason).HasMaxLength(500);
        builder.Property(s => s.ApprovedById).HasMaxLength(450);

        builder.HasOne(s => s.User)
               .WithOne(u => u.StudentProfile)
               .HasForeignKey<StudentProfile>(s => s.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.UserId).IsUnique();

        builder.HasOne(s => s.Group)
               .WithMany(g => g.Students)
               .HasForeignKey(s => s.GroupId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => new { s.Grade, s.Status });
        builder.HasIndex(s => s.GroupId);

        builder.Property(s => s.StudentCode)
       .HasMaxLength(20);

        builder.HasIndex(s => s.StudentCode)
               .IsUnique()
               .HasFilter("[StudentCode] IS NOT NULL");
    }
}