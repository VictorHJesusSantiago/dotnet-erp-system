using AutoMapper;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Entities.Inventory;

namespace ERP.Application.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<CreateProductCommand, Product>();
    }
}
