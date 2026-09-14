using FluentAssertions;
using ERP.Application.Validators.Features.SupplyChain;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class SupplyChainValidationTests
{
    [Fact]
    public async Task Should_Pass_Valid_Supplier()
    {
        var command = new CreateSupplierCommand(
            "SUP001", "Widget Corp", "sales@widget.com", "1234567890",
            null, "Manufacturing", "TAX456", null, 30, "Reliable supplier");

        var validator = new CreateSupplierCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_Supplier_Without_Code()
    {
        var command = new CreateSupplierCommand(
            "", "Widget Corp", null, null, null, null, null, null, 30, null);

        var validator = new CreateSupplierCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "SupplierCode");
    }

    [Fact]
    public async Task Should_Fail_Supplier_With_Long_PaymentTerms()
    {
        var command = new CreateSupplierCommand(
            "SUP001", "Widget Corp", null, null, null, null, null, null, 400, null);

        var validator = new CreateSupplierCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "PaymentTermsDays");
    }

    [Fact]
    public async Task Should_Pass_Valid_PurchaseOrder()
    {
        var command = new CreatePurchaseOrderCommand(
            Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(14),
            null, null, null, null,
            new List<PurchaseOrderItemCommand>
            {
                new PurchaseOrderItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    Quantity = 100,
                    UnitPrice = 5.99m,
                    Discount = 0,
                    TaxRate = 0.15m
                }
            });

        var validator = new CreatePurchaseOrderCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeTrue();
    }
}
