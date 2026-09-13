using ERP.Domain.Entities.Reporting;

namespace ERP.Tests.Factories;

public static class ReportFactory
{
    public static Report CreateReport(string name = "Test Report", string code = "RPT001")
    {
        return new Report
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            Description = $"Test {name}",
            Category = ReportCategory.Financial,
            Module = "Finance",
            Status = ReportStatus.Draft,
            IsPublic = true
        };
    }
}
