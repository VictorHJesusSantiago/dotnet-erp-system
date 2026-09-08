using ERP.Domain.Entities.HR;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Features.HR.Employees.Handlers;

public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, Guid>
{
    private readonly IEmployeeRepository _repository;

    public CreateEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            EmployeeCode = request.EmployeeCode,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            DepartmentId = request.DepartmentId,
            PositionId = request.PositionId,
            ManagerId = request.ManagerId,
            HireDate = request.HireDate,
            EmploymentType = request.EmploymentType,
            BaseSalary = request.BaseSalary,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _repository.AddAsync(employee, cancellationToken);
        return employee.Id;
    }
}

public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, Unit>
{
    private readonly IEmployeeRepository _repository;

    public UpdateEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee == null) throw new KeyNotFoundException($"Employee {request.Id} not found");

        employee.FirstName = request.FirstName;
        employee.LastName = request.LastName;
        employee.Email = request.Email;
        employee.Phone = request.Phone;
        employee.DepartmentId = request.DepartmentId;
        employee.PositionId = request.PositionId;
        employee.ManagerId = request.ManagerId;
        employee.EmploymentStatus = request.EmploymentStatus;
        employee.BaseSalary = request.BaseSalary;
        employee.LastModifiedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(employee, cancellationToken);
        return Unit.Value;
    }
}

public class DeleteEmployeeHandler : IRequestHandler<DeleteEmployeeCommand, Unit>
{
    private readonly IEmployeeRepository _repository;

    public DeleteEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee == null) throw new KeyNotFoundException($"Employee {request.Id} not found");

        await _repository.DeleteAsync(employee, cancellationToken);
        return Unit.Value;
    }
}

public class ArchiveEmployeeHandler : IRequestHandler<ArchiveEmployeeCommand, Unit>
{
    private readonly IEmployeeRepository _repository;

    public ArchiveEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(ArchiveEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee == null) throw new KeyNotFoundException($"Employee {request.Id} not found");

        employee.IsArchived = true;
        employee.ArchivedAt = DateTime.UtcNow;
        employee.ArchiveReason = request.Reason;
        await _repository.UpdateAsync(employee, cancellationToken);
        return Unit.Value;
    }
}

public class RestoreEmployeeHandler : IRequestHandler<RestoreEmployeeCommand, Unit>
{
    private readonly IEmployeeRepository _repository;

    public RestoreEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(RestoreEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee == null) throw new KeyNotFoundException($"Employee {request.Id} not found");

        employee.IsArchived = false;
        employee.ArchivedAt = null;
        employee.ArchiveReason = null;
        await _repository.UpdateAsync(employee, cancellationToken);
        return Unit.Value;
    }
}
