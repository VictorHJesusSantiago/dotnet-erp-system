using ERP.Domain.Entities.Settings;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class SettingsRepository : ISettingsRepository
{
    private readonly ApplicationDbContext _context;
    public SettingsRepository(ApplicationDbContext context) => _context = context;
    public async Task<GlobalSetting?> GetGlobalSettingAsync(string key) =>
        await _context.GlobalSettings.FirstOrDefaultAsync(s => s.Key == key);
    public async Task<IReadOnlyList<GlobalSetting>> GetGlobalSettingsByCategoryAsync(string category) =>
        await _context.GlobalSettings.Where(s => s.Category == category).ToListAsync();
    public async Task<ModuleSetting?> GetModuleSettingAsync(string module, string key) =>
        await _context.ModuleSettings.FirstOrDefaultAsync(s => s.Module == module && s.Key == key);
    public async Task<IReadOnlyList<ModuleSetting>> GetModuleSettingsAsync(string module) =>
        await _context.ModuleSettings.Where(s => s.Module == module).ToListAsync();
}
