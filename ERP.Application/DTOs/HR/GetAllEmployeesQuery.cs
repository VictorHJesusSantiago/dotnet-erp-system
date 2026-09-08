using ERP.Domain.Entities.HR;
using MediatR;

namespace ERP.Application.DTOs.HR;

public class GetAllEmployeesQuery : IRequest<IReadOnlyList<Employee>> { }
