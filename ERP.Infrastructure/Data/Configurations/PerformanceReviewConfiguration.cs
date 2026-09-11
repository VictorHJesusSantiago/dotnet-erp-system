using ERP.Domain.Entities.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class PerformanceReviewConfiguration : IEntityTypeConfiguration<PerformanceReview>
{
    public void Configure(EntityTypeBuilder<PerformanceReview> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.EmployeeId).IsRequired();
        builder.Property(e => e.ReviewerId).IsRequired();
        builder.Property(e => e.OverallRating).HasColumnType("decimal(3,2)");
        builder.Property(e => e.Comments).HasMaxLength(5000);
        builder.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeId);
        builder.HasIndex(e => new { e.EmployeeId, e.ReviewPeriodStart });
        builder.ToTable("PerformanceReviews");
    }
}
