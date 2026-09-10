using ERP.Domain.Common;

namespace ERP.Domain.Entities.Sales;

public class Customer : BaseEntity, IAuditableEntity, ISoftDeletable
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public CustomerType Type { get; set; }
    public CustomerStatus Status { get; set; }
    public string BillingAddress { get; set; } = string.Empty;
    public string BillingCity { get; set; } = string.Empty;
    public string BillingState { get; set; } = string.Empty;
    public string BillingZipCode { get; set; } = string.Empty;
    public string BillingCountry { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public string ShippingState { get; set; } = string.Empty;
    public string ShippingZipCode { get; set; } = string.Empty;
    public string ShippingCountry { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public decimal OutstandingBalance { get; set; }
    public int PaymentTermsDays { get; set; }
    public string Currency { get; set; } = "USD";
    public string PriceLevel { get; set; } = "Standard";
    public string SalesRepId { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public decimal TotalSales { get; set; }
    public DateTime? LastOrderDate { get; set; }
    public DateTime? LastPaymentDate { get; set; }
    public ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();
    public ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
    public ICollection<CustomerContact> Contacts { get; set; } = new List<CustomerContact>();
}

public enum CustomerType
{
    Individual,
    Business,
    Government,
    NonProfit
}

public enum CustomerStatus
{
    Active,
    Inactive,
    Suspended,
    CreditHold
}
