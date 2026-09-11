using ERP.Domain.Entities.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class PerformanceMetricConfiguration : IEntityTypeConfiguration<PerformanceMetric>
{
    public void Configure(EntityTypeBuilder<PerformanceMetric> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ReviewId).IsRequired();
        builder.Property(e => e.MetricName).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Score).HasColumnType("decimal(3,2)");
        builder.Property(e => e.Weight).HasColumnType("decimal(5,2)");
        builder.HasOne(e => e.Review).WithMany().HasForeignKey(e => e.ReviewId);
        builder.ToTable("PerformanceMetrics");
    }
}
