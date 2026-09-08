using ERP.Domain.Common;
using MediatR;

namespace ERP.Application.DTOs.Common;

public class PaginatedQuery<T> : IRequest<PaginatedResult<T>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }
}
