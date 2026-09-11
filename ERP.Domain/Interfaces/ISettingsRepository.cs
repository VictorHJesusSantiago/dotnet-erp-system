using ERP.Domain.Entities.Settings;

namespace ERP.Domain.Interfaces;

public interface ISettingsRepository
{
    Task<GlobalSetting?> GetGlobalSettingAsync(string key);
    Task<IReadOnlyList<GlobalSetting>> GetGlobalSettingsByCategoryAsync(string category);
    Task<ModuleSetting?> GetModuleSettingAsync(string module, string key);
    Task<IReadOnlyList<ModuleSetting>> GetModuleSettingsAsync(string module);
}
