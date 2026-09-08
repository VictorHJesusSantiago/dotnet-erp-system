using MediatR;

namespace ERP.Application.DTOs.HR;

public class DeleteEmployeeCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
}
