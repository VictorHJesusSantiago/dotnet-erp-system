using ERP.Application.DTOs.SupplyChain;
using MediatR;

namespace ERP.Application.Features.SupplyChain.Suppliers.Commands;

public record CreateSupplierCommand(
    string SupplierCode,
    string Name,
    string? Email,
    string? Phone,
    string? Website,
    string? Industry,
    string? TaxRegistrationNumber,
    AddressDto? Address,
    int PaymentTermsDays,
    string? Notes
) : IRequest<Guid>;

public record UpdateSupplierCommand(
    Guid Id,
    string Name,
    string? Email,
    string? Phone,
    string? Website,
    string? Industry,
    string? TaxRegistrationNumber,
    AddressDto? Address,
    int PaymentTermsDays,
    string? Notes
) : IRequest<Unit>;

public record DeleteSupplierCommand(Guid Id) : IRequest<Unit>;

public record AddSupplierProductCommand(
    Guid SupplierId,
    Guid ProductId,
    string? SupplierProductCode,
    decimal UnitPrice,
    int LeadTimeDays,
    int MinOrderQuantity,
    bool IsPreferred
) : IRequest<Guid>;

public record UpdateSupplierProductCommand(
    Guid SupplierProductId,
    decimal UnitPrice,
    int LeadTimeDays,
    int MinOrderQuantity,
    bool IsPreferred
) : IRequest<Unit>;

public record RemoveSupplierProductCommand(Guid SupplierProductId) : IRequest<Unit>;

public record DeactivateSupplierCommand(Guid Id) : IRequest<Unit>;

public record ReactivateSupplierCommand(Guid Id) : IRequest<Unit>;

public record BulkImportSuppliersCommand(byte[] FileContent, string Format) : IRequest<BulkImportResult>;
