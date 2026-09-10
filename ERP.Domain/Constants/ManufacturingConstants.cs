namespace ERP.Domain.Constants;

public static class ManufacturingConstants
{
    public const int MaxWorkOrderNumberLength = 30;
    public const int MaxBOMNameLength = 200;
    public const int MaxBOMCodeLength = 20;
    public const int MaxWorkCenterNameLength = 100;
    public const int MaxWorkCenterCodeLength = 20;
    public const int MaxProductionLineNameLength = 100;
    public const int MaxProductionLineCodeLength = 20;
    public const int MaxOperationNameLength = 200;
    public const int MaxQCNameLength = 200;
    public const int MaxQCCodeLength = 20;
    public const int MaxInspectionNameLength = 200;
    public const int MaxNotesLength = 2000;
    public const decimal MinQuantity = 0.01m;
    public const decimal MaxQuantity = 999999.99m;
    public const int MaxOperationsPerWorkOrder = 50;
    public const int MaxMaterialsPerWorkOrder = 100;
    public const decimal MinEfficiency = 0m;
    public const decimal MaxEfficiency = 100m;
    public const int MaxScrapPercentage = 100;
    public const decimal DefaultScrapRate = 0.05m;
}
