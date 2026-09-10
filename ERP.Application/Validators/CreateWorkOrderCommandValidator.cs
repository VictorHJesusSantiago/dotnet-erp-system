using FluentValidation;
using ERP.Application.DTOs.Manufacturing;

namespace ERP.Application.Validators;

public class CreateWorkOrderCommandValidator : AbstractValidator<CreateWorkOrderCommand>
{
    public CreateWorkOrderCommandValidator()
    {
        RuleFor(x => x.ProductCode).NotEmpty();
        RuleFor(x => x.ProductName).NotEmpty();
        RuleFor(x => x.PlannedQuantity).GreaterThan(0);
        RuleFor(x => x.PlannedEndDate).GreaterThan(x => x.PlannedStartDate);
        RuleFor(x => x.BOMId).NotEmpty();
    }
}
