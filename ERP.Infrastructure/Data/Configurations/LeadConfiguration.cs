using ERP.Domain.Entities.CRM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(l => l.LastName).IsRequired().HasMaxLength(100);
        builder.Property(l => l.Email).IsRequired().HasMaxLength(200);
        builder.HasIndex(l => l.Email);
    }
}
