using AutoMapper;
using ERP.Application.DTOs.CRM;
using ERP.Domain.Entities.CRM;

namespace ERP.Application.Mappings;

public class LeadProfile : Profile
{
    public LeadProfile()
    {
        CreateMap<CreateLeadCommand, Lead>();
    }
}
