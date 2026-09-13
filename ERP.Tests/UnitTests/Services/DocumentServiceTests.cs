using ERP.Application.Services;
using ERP.Domain.Entities.DocumentManagement;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class DocumentServiceTests
{
    private readonly Mock<IDocumentRepository> _mockRepo;
    private readonly DocumentService _service;
    public DocumentServiceTests()
    {
        _mockRepo = new Mock<IDocumentRepository>();
        _service = new DocumentService(_mockRepo.Object);
    }
    [Fact]
    public async Task Approve_ShouldUpdateStatus()
    {
        var doc = new Document { Id = Guid.NewGuid(), Status = DocumentStatus.UnderReview };
        _mockRepo.Setup(r => r.GetByIdAsync(doc.Id)).ReturnsAsync(doc);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Document>())).Returns(Task.CompletedTask);
        await _service.ApproveAsync(doc.Id, "Admin");
        Assert.Equal(DocumentStatus.Approved, doc.Status);
    }
    [Fact]
    public async Task Search_ShouldReturnDocuments()
    {
        var docs = new List<Document> { new() { Id = Guid.NewGuid(), Title = "Test" } };
        _mockRepo.Setup(r => r.SearchAsync("Test")).ReturnsAsync(docs);
        var result = await _service.SearchAsync("Test");
        Assert.Single(result);
    }
}
