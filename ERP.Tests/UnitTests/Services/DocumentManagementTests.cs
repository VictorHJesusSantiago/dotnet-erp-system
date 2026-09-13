using ERP.Application.DTOs.DocumentManagement;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class DocumentTests
{
    [Fact]
    public void DocumentDto_Should_Have_Correct_Fields()
    {
        var doc = new DocumentDto
        {
            Id = Guid.NewGuid(),
            DocumentCode = "DOC001",
            Title = "Purchase Agreement",
            Description = "Standard purchase agreement template",
            FileName = "purchase_agreement.pdf",
            ContentType = "application/pdf",
            FileSize = 1024 * 512,
            Category = "Contracts",
            Tags = new List<string> { "contract", "purchase", "template" },
            UploadedBy = "John Doe",
            UploadedAt = DateTime.UtcNow,
            Version = 1,
            Status = "Active"
        };
        doc.DocumentCode.Should().Be("DOC001");
        doc.Tags.Should().HaveCount(3);
    }

    [Fact]
    public void DocumentDto_Should_Support_Various_Categories()
    {
        var categories = new[] { "Contracts", "Invoices", "Reports", "Policies", "Templates", "Correspondence", "Other" };
        foreach (var category in categories)
        {
            var dto = new DocumentDto { Category = category };
            dto.Category.Should().Be(category);
        }
    }

    [Fact]
    public void DocumentDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "Draft", "Active", "Archived", "Deleted" };
        foreach (var status in statuses)
        {
            var dto = new DocumentDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }

    [Fact]
    public void DocumentDetailDto_Should_Have_All_Fields()
    {
        var doc = new DocumentDetailDto
        {
            Id = Guid.NewGuid(),
            DocumentCode = "DOC001",
            Title = "Purchase Agreement",
            Description = "Standard purchase agreement",
            FileName = "purchase_agreement.pdf",
            ContentType = "application/pdf",
            FileSize = 1024 * 512,
            Category = "Contracts",
            Tags = new List<string> { "contract", "purchase" },
            UploadedBy = "John Doe",
            UploadedAt = DateTime.UtcNow,
            Version = 3,
            Status = "Active",
            EntityId = Guid.NewGuid(),
            EntityType = "PurchaseOrder",
            Versions = new List<DocumentVersionDto>
            {
                new DocumentVersionDto { VersionNumber = 1, UploadedBy = "John Doe", UploadedAt = DateTime.UtcNow.AddDays(-30) },
                new DocumentVersionDto { VersionNumber = 2, UploadedBy = "Jane Doe", UploadedAt = DateTime.UtcNow.AddDays(-15) },
                new DocumentVersionDto { VersionNumber = 3, UploadedBy = "John Doe", UploadedAt = DateTime.UtcNow }
            },
            Permissions = new List<DocumentPermissionDto>
            {
                new DocumentPermissionDto { UserId = Guid.NewGuid(), UserName = "John Doe", Permission = "Full" },
                new DocumentPermissionDto { UserId = Guid.NewGuid(), UserName = "Jane Doe", Permission = "Read" }
            }
        };
        doc.Versions.Should().HaveCount(3);
        doc.Permissions.Should().HaveCount(2);
    }
}

public class DocumentVersionTests
{
    [Fact]
    public void DocumentVersionDto_Should_Have_Correct_Fields()
    {
        var version = new DocumentVersionDto
        {
            Id = Guid.NewGuid(),
            DocumentId = Guid.NewGuid(),
            VersionNumber = 2,
            FileName = "purchase_agreement_v2.pdf",
            FileSize = 1024 * 600,
            UploadedBy = "Jane Doe",
            UploadedAt = DateTime.UtcNow,
            Notes = "Updated terms and conditions"
        };
        version.VersionNumber.Should().Be(2);
        version.Notes.Should().Be("Updated terms and conditions");
    }

    [Fact]
    public void DocumentVersionDto_Should_Handle_Incrementing_Versions()
    {
        var versions = new List<DocumentVersionDto>
        {
            new DocumentVersionDto { VersionNumber = 1 },
            new DocumentVersionDto { VersionNumber = 2 },
            new DocumentVersionDto { VersionNumber = 3 }
        };
        var latest = versions.OrderByDescending(v => v.VersionNumber).First();
        latest.VersionNumber.Should().Be(3);
    }
}

public class DocumentPermissionTests
{
    [Fact]
    public void DocumentPermissionDto_Should_Have_Correct_Fields()
    {
        var permission = new DocumentPermissionDto
        {
            Id = Guid.NewGuid(),
            DocumentId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            UserName = "John Doe",
            Permission = "Full",
            GrantedAt = DateTime.UtcNow,
            GrantedBy = "Admin"
        };
        permission.Permission.Should().Be("Full");
    }

    [Fact]
    public void DocumentPermissionDto_Should_Support_Permission_Types()
    {
        var permissions = new[] { "Read", "Write", "Full", "None" };
        foreach (var perm in permissions)
        {
            var dto = new DocumentPermissionDto { Permission = perm };
            dto.Permission.Should().Be(perm);
        }
    }
}

public class DocumentFolderTests
{
    [Fact]
    public void DocumentFolderDto_Should_Have_Correct_Fields()
    {
        var folder = new DocumentFolderDto
        {
            Id = Guid.NewGuid(),
            Name = "Contracts",
            ParentId = null,
            Path = "/Contracts",
            DocumentCount = 25,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "Admin"
        };
        folder.Name.Should().Be("Contracts");
        folder.DocumentCount.Should().Be(25);
    }

    [Fact]
    public void DocumentFolderDto_Should_Support_Nesting()
    {
        var root = new DocumentFolderDto { Id = Guid.NewGuid(), Name = "Documents", Path = "/Documents" };
        var child = new DocumentFolderDto { Id = Guid.NewGuid(), Name = "Contracts", ParentId = root.Id, Path = "/Documents/Contracts" };
        var grandchild = new DocumentFolderDto { Id = Guid.NewGuid(), Name = "Active", ParentId = child.Id, Path = "/Documents/Contracts/Active" };
        grandchild.ParentId.Should().Be(child.Id);
    }
}
