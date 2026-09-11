namespace ERP.Domain.Enums;

public enum AccountType
{
    Asset,
    Liability,
    Equity,
    Revenue,
    Expense,
    ContraAsset,
    ContraLiability,
    ContraEquity,
    ContraRevenue,
    ContraExpense
}

public enum JournalEntryStatus
{
    Draft,
    PendingApproval,
    Approved,
    Posted,
    Reversed,
    Cancelled
}

public enum BudgetStatus
{
    Draft,
    PendingApproval,
    Approved,
    Active,
    Closed,
    Cancelled
}

public enum AssetStatus
{
    Active,
    FullyDepreciated,
    Disposed,
    Sold,
    UnderMaintenance,
    Retired
}

public enum DepreciationMethod
{
    StraightLine,
    DecliningBalance,
    SumOfYearsDigits,
    UnitsOfProduction
}

public enum TaxType
{
    SalesTax,
    PurchaseTax,
    VAT,
    GST,
    WithholdingTax,
    IncomeTax,
    PropertyTax,
    ExciseTax
}

public enum CurrencyCode
{
    USD,
    EUR,
    GBP,
    JPY,
    CAD,
    AUD,
    CHF,
    CNY,
    INR,
    BRL
}
