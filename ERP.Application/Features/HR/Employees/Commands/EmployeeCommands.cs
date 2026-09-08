using ERP.Application.DTOs.HR;
using MediatR;

namespace ERP.Application.Features.HR.Employees.Commands;

public record CreateEmployeeCommand(
    string EmployeeCode,
    string FirstName,
    string LastName,
    string? Email,
    string? Phone,
    Guid? DepartmentId,
    Guid? PositionId,
    Guid? ManagerId,
    DateTime HireDate,
    string EmploymentType,
    decimal? BaseSalary
) : IRequest<Guid>;

public record UpdateEmployeeCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string? Phone,
    Guid? DepartmentId,
    Guid? PositionId,
    Guid? ManagerId,
    string EmploymentStatus,
    decimal? BaseSalary
) : IRequest<Unit>;

public record DeleteEmployeeCommand(Guid Id) : IRequest<Unit>;

public record ArchiveEmployeeCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record RestoreEmployeeCommand(Guid Id) : IRequest<Unit>;

public record BulkImportEmployeesCommand(byte[] FileContent, string Format) : IRequest<BulkImportResult>;

public record BulkUpdateEmployeesCommand(List<EmployeeBulkUpdateDto> Updates) : IRequest<BulkUpdateResult>;

public record BulkDeleteEmployeesCommand(List<Guid> Ids) : IRequest<int>;

public class BulkImportResult
{
    public int TotalRows { get; set; }
    public int SuccessCount { get; set; }
    public int ErrorCount { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class BulkUpdateResult
{
    public int TotalRows { get; set; }
    public int SuccessCount { get; set; }
    public int ErrorCount { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class EmployeeBulkUpdateDto
{
    public Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? EmploymentStatus { get; set; }
}
