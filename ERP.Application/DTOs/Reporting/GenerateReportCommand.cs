using MediatR;

namespace ERP.Application.DTOs.Reporting;

public class GenerateReportCommand : IRequest<string>
{
    public Guid ReportId { get; set; }
    public Dictionary<string, string> Parameters { get; set; } = new();
}
