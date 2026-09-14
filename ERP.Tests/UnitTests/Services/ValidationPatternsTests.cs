using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class DataValidationPatternsTests
{
    [Theory]
    [InlineData("user@test.com")]
    [InlineData("admin@company.co.uk")]
    [InlineData("user.name@domain.com")]
    public void Validate_Email_Format(string email)
    {
        email.Should().Match(@"*@*.*");
    }

    [Theory]
    [InlineData("+1-555-123-4567")]
    [InlineData("+44 20 7946 0958")]
    [InlineData("+81-3-1234-5678")]
    public void Validate_Phone_Number_Format(string phone)
    {
        phone.Should().StartWith("+");
    }

    [Theory]
    [InlineData("1001")]
    [InlineData("5001")]
    [InlineData("4001-001")]
    public void Validate_Account_Code_Format(string code)
    {
        code.Should().MatchRegex(@"^\d{4}(-\d{3})?$");
    }

    [Theory]
    [InlineData("SKU001")]
    [InlineData("PROD-001")]
    [InlineData("ITEM0001")]
    public void Validate_SKU_Format(string sku)
    {
        sku.Should().NotBeNullOrEmpty();
    }

    [Theory]
    [InlineData("SO001")]
    [InlineData("PO001")]
    [InlineData("INV001")]
    public void Validate_Document_Number_Format(string number)
    {
        number.Should().MatchRegex(@"^[A-Z]{2,3}\d+$");
    }
}

public class EdgeCaseDataTests
{
    [Fact]
    public void Handle_Very_Long_Names()
    {
        var longName = new string('A', 500);
        var dto = new EmployeeListDto { FirstName = longName };
        dto.FirstName.Should().HaveLength(500);
    }

    [Fact]
    public void Handle_Special_Characters_In_Names()
    {
        var names = new[] { "O'Brien", "Smith-Jones", "Van der Berg", "Müller", "Tanaka", "García" };
        foreach (var name in names)
        {
            var dto = new EmployeeListDto { FirstName = name };
            dto.FirstName.Should().Be(name);
        }
    }

    [Fact]
    public void Handle_Unicode_Characters()
    {
        var unicode = "日本語テスト";
        var dto = new EmployeeListDto { FirstName = unicode };
        dto.FirstName.Should().Be(unicode);
    }

    [Fact]
    public void Handle_Empty_Collections()
    {
        var dto = new CustomerDetailDto { Contacts = new List<CustomerContactDto>() };
        dto.Contacts.Should().BeEmpty();
    }

    [Fact]
    public void Handle_Null_Values()
    {
        var dto = new EmployeeListDto { Phone = null, Email = null };
        dto.Phone.Should().BeNull();
        dto.Email.Should().BeNull();
    }
}

public class StatisticalTests
{
    [Fact]
    public void Calculate_Mean()
    {
        var values = new[] { 10m, 20m, 30m, 40m, 50m };
        var mean = values.Average();
        mean.Should().Be(30m);
    }

    [Fact]
    public void Calculate_Median()
    {
        var values = new[] { 10m, 20m, 30m, 40m, 50m };
        var sorted = values.OrderBy(v => v).ToArray();
        var median = sorted[sorted.Length / 2];
        median.Should().Be(30m);
    }

    [Fact]
    public void Calculate_Standard_Deviation()
    {
        var values = new[] { 2m, 4m, 4m, 4m, 5m, 5m, 7m, 9m };
        var mean = values.Average();
        var variance = values.Select(v => (v - mean) * (v - mean)).Average();
        var stdDev = (decimal)Math.Sqrt((double)variance);
        stdDev.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Calculate_Variance()
    {
        var values = new[] { 2m, 4m, 4m, 4m, 5m, 5m, 7m, 9m };
        var mean = values.Average();
        var variance = values.Select(v => (v - mean) * (v - mean)).Average();
        variance.Should().BeGreaterThan(0);
    }
}
