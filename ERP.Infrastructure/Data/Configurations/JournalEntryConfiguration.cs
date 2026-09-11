using ERP.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.HasKey(je => je.Id);
        builder.Property(je => je.EntryNumber).IsRequired().HasMaxLength(50);
        builder.Property(je => je.TotalDebit).HasColumnType("decimal(18,2)");
        builder.Property(je => je.TotalCredit).HasColumnType("decimal(18,2)");
        builder.HasIndex(je => je.EntryNumber).IsUnique();
        builder.HasMany(je => je.Lines).WithOne(l => l.JournalEntry).HasForeignKey(l => l.JournalEntryId).OnDelete(DeleteBehavior.Cascade);
    }
}
