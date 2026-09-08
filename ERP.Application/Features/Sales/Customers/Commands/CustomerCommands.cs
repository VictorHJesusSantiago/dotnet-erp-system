using ERP.Application.DTOs.Sales;
using MediatR;

namespace ERP.Application.Features.Sales.Customers.Commands;

public record CreateCustomerCommand(
    string CustomerCode,
    string Name,
    string? Email,
    string? Phone,
    string? Website,
    string? Industry,
    string? TaxRegistrationNumber,
    AddressDto? BillingAddress,
    AddressDto? ShippingAddress,
    string? Notes
) : IRequest<Guid>;

public record UpdateCustomerCommand(
    Guid Id,
    string Name,
    string? Email,
    string? Phone,
    string? Website,
    string? Industry,
    string? TaxRegistrationNumber,
    AddressDto? BillingAddress,
    AddressDto? ShippingAddress,
    string? Notes
) : IRequest<Unit>;

public record DeleteCustomerCommand(Guid Id) : IRequest<Unit>;

public record AddCustomerContactCommand(
    Guid CustomerId,
    string FirstName,
    string LastName,
    string? Email,
    string? Phone,
    string? Title,
    bool IsPrimary
) : IRequest<Guid>;

public record UpdateCustomerContactCommand(
    Guid ContactId,
    string FirstName,
    string LastName,
    string? Email,
    string? Phone,
    string? Title,
    bool IsPrimary
) : IRequest<Unit>;

public record DeleteCustomerContactCommand(Guid ContactId) : IRequest<Unit>;

public record DeactivateCustomerCommand(Guid Id) : IRequest<Unit>;

public record ReactivateCustomerCommand(Guid Id) : IRequest<Unit>;

public record MergeCustomersCommand(Guid PrimaryCustomerId, Guid MergeCustomerId) : IRequest<Unit>;

public record BulkImportCustomersCommand(byte[] FileContent, string Format) : IRequest<BulkImportResult>;

public record BulkDeleteCustomersCommand(List<Guid> Ids) : IRequest<int>;
