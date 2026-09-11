using ERP.Domain.Entities.Manufacturing;

namespace ERP.Domain.Interfaces;

public interface IBOMRepository : IRepository<BillOfMaterial>
{
    Task<BillOfMaterial?> GetByCodeAsync(string code);
    Task<IReadOnlyList<BillOfMaterial>> GetByProductAsync(string productCode);
    Task<BillOfMaterial?> GetDefaultBOMAsync(string productCode);
}
