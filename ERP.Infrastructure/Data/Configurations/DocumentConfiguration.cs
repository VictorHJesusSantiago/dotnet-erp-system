using ERP.Domain.Entities.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Title).IsRequired().HasMaxLength(200);
        builder.Property(d => d.FileName).IsRequired().HasMaxLength(255);
        builder.HasIndex(d => d.Title);
        builder.HasOne(d => d.DocumentType).WithMany(t => t.Documents).HasForeignKey(d => d.DocumentTypeId);
    }
}
