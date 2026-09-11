using ERP.Domain.Entities.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.HasKey(wo => wo.Id);
        builder.Property(wo => wo.OrderNumber).IsRequired().HasMaxLength(50);
        builder.Property(wo => wo.PlannedQuantity).HasColumnType("decimal(18,2)");
        builder.Property(wo => wo.CompletedQuantity).HasColumnType("decimal(18,2)");
        builder.HasIndex(wo => wo.OrderNumber).IsUnique();
        builder.HasOne(wo => wo.BOM).WithMany(b => b.WorkOrders).HasForeignKey(wo => wo.BOMId);
        builder.HasOne(wo => wo.WorkCenter).WithMany(wc => wc.WorkOrders).HasForeignKey(wo => wo.WorkCenterId);
    }
}
