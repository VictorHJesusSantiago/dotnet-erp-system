using ERP.Domain.Common;

namespace ERP.Domain.Entities.Settings;

public class Company : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public string FiscalYearStart { get; set; } = "January";
    public string DateFormat { get; set; } = "MM/dd/yyyy";
    public string TimeFormat { get; set; } = "HH:mm:ss";
    public string TimeZone { get; set; } = "UTC";
    public string BaseCurrency { get; set; } = "USD";
    public string CompanyCode { get; set; } = string.Empty;
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
    public ICollection<FiscalYear> FiscalYears { get; set; } = new List<FiscalYear>();
}
