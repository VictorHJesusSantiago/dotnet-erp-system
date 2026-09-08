using ERP.Domain.Entities.HR;
using MediatR;

namespace ERP.Application.DTOs.HR;

public class GetEmployeeByIdQuery : IRequest<Employee?>
{
    public Guid Id { get; set; }
}
