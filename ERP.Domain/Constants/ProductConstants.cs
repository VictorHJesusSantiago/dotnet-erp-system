namespace ERP.Domain.Constants;

public static class ProductConstants
{
    public const int MaxNameLength = 200;
    public const int MaxSKUlength = 50;
    public const int MaxBarcodeLength = 50;
    public const int MaxDescriptionLength = 2000;
    public const int MaxCategoryNameLength = 100;
    public const int MaxCategoryCodeLength = 20;
    public const int MaxUnitOfMeasureLength = 20;
    public const int MaxBrandLength = 100;
    public const int MaxModelLength = 100;
    public const int MaxVariantNameLength = 100;
    public const int MaxVariantCodeLength = 20;
    public const int MaxWarehouseNameLength = 100;
    public const int MaxWarehouseCodeLength = 20;
    public const int MaxLocationLength = 50;
    public const decimal MinPrice = 0.01m;
    public const decimal MaxPrice = 99999999.99m;
    public const decimal MinCost = 0m;
    public const decimal MaxCost = 99999999.99m;
    public const int MinReorderLevel = 0;
    public const int MaxReorderLevel = 99999;
    public const int MaxBatchNumberLength = 50;
    public const int MaxSerialNumberLength = 50;
    public const int ExpiryWarningDays = 30;
}
