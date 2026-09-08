using ERP.Domain.Entities.Finance;
using MediatR;

namespace ERP.Application.DTOs.Finance;

public class GetAllAccountsQuery : IRequest<IReadOnlyList<Account>> { }
