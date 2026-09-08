using AutoMapper;
using ERP.Application.DTOs.Sales;
using ERP.Domain.Entities.Sales;

namespace ERP.Application.Mappings;

public class SalesOrderProfile : Profile
{
    public SalesOrderProfile()
    {
        CreateMap<SalesOrder, SalesOrderDto>();
        CreateMap<SalesOrderItem, SalesOrderItemDto>();
    }
}

public class SalesOrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class SalesOrderItemDto2
{
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
