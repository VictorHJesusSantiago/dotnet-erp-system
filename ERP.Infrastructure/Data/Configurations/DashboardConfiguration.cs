using ERP.Domain.Entities.Reporting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class DashboardConfiguration : IEntityTypeConfiguration<Dashboard>
{
    public void Configure(EntityTypeBuilder<Dashboard> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Name).IsRequired().HasMaxLength(200);
        builder.HasMany(d => d.Widgets).WithOne(w => w.Dashboard).HasForeignKey(w => w.DashboardId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(d => d.Shares).WithOne(s => s.Dashboard).HasForeignKey(s => s.DashboardId).OnDelete(DeleteBehavior.Cascade);
    }
}
