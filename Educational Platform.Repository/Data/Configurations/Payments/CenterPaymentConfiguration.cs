using Educational_Platform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Educational_Platform.Repository.Data.Configurations;

public class CenterPaymentConfiguration : IEntityTypeConfiguration<CenterPayment>
{
    public void Configure(EntityTypeBuilder<CenterPayment> builder)
    {
        builder.ToTable("CenterPayments");

        builder.Property(p => p.Amount)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(p => p.ReceiptUrl)
               .HasMaxLength(500);

        builder.Property(p => p.TransactionReference)
               .HasMaxLength(100);

        builder.Property(p => p.RejectReason)
               .HasMaxLength(500);

        builder.Property(p => p.Notes)
               .HasMaxLength(500);

        builder.HasOne(p => p.StudentProfile)
               .WithMany()
               .HasForeignKey(p => p.StudentProfileId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Group)
               .WithMany()
               .HasForeignKey(p => p.GroupId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ApprovedBy)
               .WithMany()
               .HasForeignKey(p => p.ApprovedById)
               .OnDelete(DeleteBehavior.SetNull);

        // Indexes فائقة السرعة للتقارير
        builder.HasIndex(p => new { p.StudentProfileId, p.Month, p.Year });
        builder.HasIndex(p => new { p.GroupId, p.Month, p.Year, p.PaymentStatus });
        builder.HasIndex(p => p.PaymentStatus);
    }
}