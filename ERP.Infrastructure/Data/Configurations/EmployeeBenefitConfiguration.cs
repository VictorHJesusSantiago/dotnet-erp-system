using ERP.Domain.Entities.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class EmployeeBenefitConfiguration : IEntityTypeConfiguration<EmployeeBenefit>
{
    public void Configure(EntityTypeBuilder<EmployeeBenefit> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.EmployeeId).IsRequired();
        builder.Property(e => e.BenefitTypeId).IsRequired();
        builder.Property(e => e.StartDate).IsRequired();
        builder.Property(e => e.ContributionAmount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.EmployeeContribution).HasColumnType("decimal(18,2)");
        builder.Property(e => e.EmployerContribution).HasColumnType("decimal(18,2)");
        builder.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeId);
        builder.HasOne(e => e.BenefitType).WithMany().HasForeignKey(e => e.BenefitTypeId);
        builder.ToTable("EmployeeBenefits");
    }
}
