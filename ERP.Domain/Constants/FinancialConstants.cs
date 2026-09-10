namespace ERP.Domain.Constants;

public static class FinancialConstants
{
    public const int MaxAccountCodeLength = 20;
    public const int MaxAccountNameLength = 200;
    public const int MaxJournalEntryDescriptionLength = 500;
    public const int MaxCurrencyCodeLength = 3;
    public const int MaxCurrencyNameLength = 50;
    public const int DecimalPlaces = 2;
    public const decimal MaxDebitAmount = 999999999999.99m;
    public const decimal MaxCreditAmount = 999999999999.99m;
    public const decimal DefaultTaxRate = 0.15m;
    public const decimal MinExchangeRate = 0.0001m;
    public const decimal MaxExchangeRate = 999999.9999m;
    public const int FiscalYearStartMonth = 4;
    public const int MaxBudgetNameLength = 200;
    public const int MaxFiscalYearNameLength = 50;
    public const int MaxPeriodNameLength = 50;
    public const int MaxAssetCodeLength = 20;
    public const int MaxAssetNameLength = 200;
    public const int MaxTaxCodeLength = 20;
    public const int MaxTaxNameLength = 100;
}
