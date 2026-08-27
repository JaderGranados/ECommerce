using FluentValidation;

namespace ECommerce.Application.Orders.SubmitOrder;

public sealed class SubmitOrderCommandValidator
    : AbstractValidator<SubmitOrderCommand>
{
    public SubmitOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty();
    }
}