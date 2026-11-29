using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Repository.Data.Configurations;
public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.Property(a => a.Action)
               .IsRequired()
               .HasMaxLength(100);
        builder.Property(a => a.EntityName)
               .IsRequired()
               .HasMaxLength(100);
        builder.Property(a => a.EntityId)
               .HasMaxLength(450);
        builder.Property(a => a.UserId)
               .HasMaxLength(450);
        builder.Property(a => a.UserName)
               .HasMaxLength(150);
        builder.Property(a => a.IpAddress)
               .HasMaxLength(50);
        // Indexes لسرعة البحث والفلترة في لوحة الأدمن
        builder.HasIndex(a => a.Action);
        builder.HasIndex(a => a.UserId);
        builder.HasIndex(a => a.CreatedAt);
    }
}