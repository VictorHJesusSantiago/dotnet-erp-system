using MediatR;

namespace ERP.Application.DTOs.SupplyChain;

public class CreateSupplierCommand : IRequest<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public int PaymentTermsDays { get; set; }
    public string Currency { get; set; } = "USD";
}
