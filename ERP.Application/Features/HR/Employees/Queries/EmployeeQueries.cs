using ERP.Application.DTOs.HR;
using MediatR;

namespace ERP.Application.Features.HR.Employees.Queries;

public record GetEmployeesQuery(
    int Page = 1,
    int PageSize = 20,
    string? SearchTerm = null,
    Guid? DepartmentId = null,
    string? EmploymentStatus = null,
    string? SortBy = null,
    bool SortDescending = false
) : IRequest<PaginatedList<EmployeeListDto>>;

public record GetEmployeeByIdQuery(Guid Id) : IRequest<EmployeeDetailDto>;

public record GetEmployeeByCodeQuery(string Code) : IRequest<EmployeeDetailDto>;

public record GetEmployeeSummaryQuery() : IRequest<EmployeeSummaryDto>;

public record GetEmployeeAttendanceQuery(
    Guid EmployeeId,
    DateTime StartDate,
    DateTime EndDate
) : IRequest<IReadOnlyList<AttendanceDto>>;

public record GetEmployeeLeavesQuery(
    Guid EmployeeId,
    string? Status = null
) : IRequest<IReadOnlyList<LeaveDto>>;

public record GetEmployeePayrollQuery(
    Guid EmployeeId,
    int Year,
    int? Month = null
) : IRequest<IReadOnlyList<PayrollDto>>;

public record GetEmployeePerformanceQuery(
    Guid EmployeeId
) : IRequest<IReadOnlyList<PerformanceReviewDto>>;

public record ExportEmployeesQuery(
    string Format,
    List<string>? Columns = null,
    Guid? DepartmentId = null,
    string? EmploymentStatus = null
) : IRequest<byte[]>;

public record GetDepartmentEmployeesQuery(Guid DepartmentId) : IRequest<IReadOnlyList<EmployeeListDto>>;

public record GetManagerDirectReportsQuery(Guid ManagerId) : IRequest<IReadOnlyList<EmployeeListDto>>;
