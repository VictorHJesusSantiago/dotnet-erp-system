using FluentValidation;

namespace ERP.Application.Validators.Features.Sales;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.CustomerCode)
            .NotEmpty().WithMessage("Customer code is required")
            .MaximumLength(20).WithMessage("Customer code must not exceed 20 characters");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Customer name is required")
            .MaximumLength(200).WithMessage("Customer name must not exceed 200 characters");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email address");

        RuleFor(x => x.Phone)
            .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("Phone must not exceed 20 characters");

        RuleFor(x => x.Website)
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.Absolute)).When(x => !string.IsNullOrEmpty(x.Website))
            .WithMessage("Invalid website URL");
    }
}

public class CreateSalesOrderCommandValidator : AbstractValidator<CreateSalesOrderCommand>
{
    public CreateSalesOrderCommandValidator()
    {
        RuleFor(x => x.OrderDate)
            .NotEmpty().WithMessage("Order date is required");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one order item is required")
            .Must(x => x.Count <= 500).WithMessage("Maximum 500 items per order");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductName)
                .NotEmpty().WithMessage("Product name is required");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero");

            item.RuleFor(i => i.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price must be non-negative");
        });
    }
}

public class CreateQuoteCommandValidator : AbstractValidator<CreateQuotationCommand>
{
    public CreateQuoteCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Customer is required");

        RuleFor(x => x.ValidUntil)
            .GreaterThan(DateTime.UtcNow).WithMessage("Quote expiry must be in the future");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one quote item is required");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductName)
                .NotEmpty().WithMessage("Product name is required");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero");

            item.RuleFor(i => i.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price must be non-negative");
        });
    }
}

public record CreateQuotationCommand(
    Guid CustomerId,
    DateTime QuoteDate,
    DateTime ValidUntil,
    string? Notes,
    List<QuotationItemDto> Items
) : MediatR.IRequest<Guid>;

public class QuotationItemDto
{
    public Guid? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public string? Notes { get; set; }
}
