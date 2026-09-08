using MediatR;

namespace ERP.Application.DTOs.Settings;

public class UpdateGlobalSettingCommand : IRequest<Unit>
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
