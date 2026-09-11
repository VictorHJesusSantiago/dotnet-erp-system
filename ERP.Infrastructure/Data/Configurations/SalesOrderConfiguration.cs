using ERP.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class SalesOrderConfiguration : IEntityTypeConfiguration<SalesOrder>
{
    public void Configure(EntityTypeBuilder<SalesOrder> builder)
    {
        builder.HasKey(so => so.Id);
        builder.Property(so => so.OrderNumber).IsRequired().HasMaxLength(50);
        builder.Property(so => so.SubTotal).HasColumnType("decimal(18,2)");
        builder.Property(so => so.TaxAmount).HasColumnType("decimal(18,2)");
        builder.Property(so => so.TotalAmount).HasColumnType("decimal(18,2)");
        builder.HasIndex(so => so.OrderNumber).IsUnique();
        builder.HasOne(so => so.Customer).WithMany(c => c.SalesOrders).HasForeignKey(so => so.CustomerId);
        builder.HasMany(so => so.Items).WithOne(i => i.SalesOrder).HasForeignKey(i => i.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
