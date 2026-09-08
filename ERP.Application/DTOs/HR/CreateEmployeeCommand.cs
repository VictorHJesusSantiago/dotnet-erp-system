using MediatR;

namespace ERP.Application.DTOs.HR;

public class CreateEmployeeCommand : IRequest<Guid>
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public Guid PositionId { get; set; }
}
