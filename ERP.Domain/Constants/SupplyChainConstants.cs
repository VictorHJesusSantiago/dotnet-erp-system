namespace ERP.Domain.Constants;

public static class SupplyChainConstants
{
    public const int MaxSupplierNameLength = 200;
    public const int MaxSupplierCodeLength = 20;
    public const int MaxContactNameLength = 100;
    public const int MaxPhoneNumberLength = 20;
    public const int MaxEmailLength = 255;
    public const int MaxAddressLength = 500;
    public const int MaxPONumberLength = 30;
    public const int MaxGRNNumberLength = 30;
    public const int MaxInvoiceNumberLength = 30;
    public const int MaxNotesLength = 2000;
    public const int MaxProductNameLength = 200;
    public const int MaxSKUlength = 50;
    public const decimal MinOrderAmount = 0.01m;
    public const decimal MaxOrderAmount = 99999999.99m;
    public const int MaxOrderItems = 500;
    public const int DefaultPaymentTermsDays = 30;
    public const int MaxPaymentTermsDays = 365;
    public const decimal MinLeadTimeDays = 1;
    public const decimal MaxLeadTimeDays = 365;
    public const int MaxSupplierProductCodeLength = 50;
    public const int MaxWarehouseNameLength = 100;
    public const int MaxWarehouseCodeLength = 20;
}
