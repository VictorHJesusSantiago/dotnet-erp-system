using AutoMapper;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Entities.Finance;

namespace ERP.Application.Mappings;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<CreateAccountCommand, Account>();
    }
}
