using ERP.Application.DTOs.Sales;
using MediatR;

namespace ERP.Application.Features.Sales.Customers.Queries;

public record GetCustomersQuery(
    string? SearchTerm = null,
    bool? IsActive = null,
    string? Industry = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<CustomerListDto>>;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDetailDto>;

public record GetCustomerByCodeQuery(string Code) : IRequest<CustomerDetailDto>;

public record GetCustomerOrdersQuery(
    Guid CustomerId,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<SalesOrderListDto>>;

public record GetCustomerInvoicesQuery(
    Guid CustomerId,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<SalesInvoiceDto>>;

public record GetCustomerPaymentsQuery(
    Guid CustomerId,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<CustomerPaymentDto>>;

public record GetCustomerSummaryQuery(Guid Id) : IRequest<CustomerSummaryDto>;

public record GetTopCustomersQuery(int Count = 10) : IRequest<IReadOnlyList<CustomerListDto>>;

public record GetCustomerActivityQuery(
    Guid CustomerId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<IReadOnlyList<CustomerActivityDto>>;

public record ExportCustomersQuery(string Format, List<string>? Columns = null) : IRequest<byte[]>;

public record GetCustomerAgingReportQuery() : IRequest<CustomerAgingReportDto>;

public class CustomerListDto
{
    public Guid Id { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Industry { get; set; }
    public decimal TotalSales { get; set; }
    public decimal OutstandingBalance { get; set; }
    public int OrderCount { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CustomerDetailDto
{
    public Guid Id { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? Industry { get; set; }
    public string? TaxRegistrationNumber { get; set; }
    public AddressDto? BillingAddress { get; set; }
    public AddressDto? ShippingAddress { get; set; }
    public string? Notes { get; set; }
    public decimal CreditLimit { get; set; }
    public int PaymentTermsDays { get; set; }
    public bool IsActive { get; set; }
    public List<CustomerContactDto> Contacts { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class CustomerContactDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Title { get; set; }
    public bool IsPrimary { get; set; }
}

public class AddressDto
{
    public string? Street1 { get; set; }
    public string? Street2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
}

public class SalesOrderListDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
}

public class SalesInvoiceDto
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Balance => Amount - PaidAmount;
    public string Status { get; set; } = string.Empty;
}

public class CustomerPaymentDto
{
    public Guid Id { get; set; }
    public string PaymentNumber { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? Reference { get; set; }
}

public class CustomerSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TotalSales { get; set; }
    public decimal OutstandingBalance { get; set; }
    public int TotalOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public DateTime? LastOrderDate { get; set; }
    public List<ChartDataDto> SalesTrend { get; set; } = new();
}

public class CustomerActivityDto
{
    public DateTime Date { get; set; }
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
}

public class CustomerAgingReportDto
{
    public decimal TotalOutstanding { get; set; }
    public decimal Current { get; set; }
    public decimal Days1To30 { get; set; }
    public decimal Days31To60 { get; set; }
    public decimal Days61To90 { get; set; }
    public decimal Over90Days { get; set; }
    public List<CustomerAgingDetailDto> Customers { get; set; } = new();
}

public class CustomerAgingDetailDto
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalOutstanding { get; set; }
    public decimal Current { get; set; }
    public decimal Days1To30 { get; set; }
    public decimal Days31To60 { get; set; }
    public decimal Days61To90 { get; set; }
    public decimal Over90Days { get; set; }
}

public class ChartDataDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string? Color { get; set; }
}
