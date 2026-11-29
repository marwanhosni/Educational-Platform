using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Repository.Data.Configurations;
public class SiteSettingsConfiguration : IEntityTypeConfiguration<SiteSettings>
{
    public void Configure(EntityTypeBuilder<SiteSettings> builder)
    {
        builder.ToTable("SiteSettings");

        builder.Property(s => s.PlatformName).IsRequired().HasMaxLength(150);
        builder.Property(s => s.TeacherName).IsRequired().HasMaxLength(150);
        builder.Property(s => s.SubjectName).IsRequired().HasMaxLength(100);
        builder.Property(s => s.TeacherBio).HasMaxLength(1000);
        builder.Property(s => s.TeacherPhotoUrl).HasMaxLength(500);
    }
}