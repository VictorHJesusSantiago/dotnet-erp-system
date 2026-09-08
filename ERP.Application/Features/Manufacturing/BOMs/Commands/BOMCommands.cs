using MediatR;

namespace ERP.Application.Features.Manufacturing.BOMs.Commands;

public record CreateBOMCommand(
    string Code,
    string Name,
    Guid ProductId,
    int Version,
    decimal Quantity,
    string? Notes,
    List<BOMItemCommand> Items
) : IRequest<Guid>;

public record UpdateBOMCommand(
    Guid Id,
    string Name,
    decimal Quantity,
    string? Notes,
    List<BOMItemCommand> Items
) : IRequest<Unit>;

public record DeleteBOMCommand(Guid Id) : IRequest<Unit>;

public record ActivateBOMCommand(Guid Id) : IRequest<Unit>;

public record DeactivateBOMCommand(Guid Id) : IRequest<Unit>;

public record CloneBOMCommand(Guid Id, int NewVersion) : IRequest<Guid>;

public record AddBOMItemCommand(
    Guid BOMId,
    Guid ProductId,
    decimal Quantity,
    decimal? ScrapRate,
    string? Notes
) : IRequest<Guid>;

public record UpdateBOMItemCommand(
    Guid ItemId,
    decimal Quantity,
    decimal? ScrapRate,
    string? Notes
) : IRequest<Unit>;

public record RemoveBOMItemCommand(Guid ItemId) : IRequest<Unit>;

public class BOMItemCommand
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? ScrapRate { get; set; }
    public string? Notes { get; set; }
}
