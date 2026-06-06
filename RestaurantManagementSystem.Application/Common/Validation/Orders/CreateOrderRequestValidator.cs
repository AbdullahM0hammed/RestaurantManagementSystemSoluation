using FluentValidation;
using RestaurantManagementSystem.Application.DTOs.Orders;

namespace RestaurantManagementSystem.Application.Common.Validation.Orders
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(request => request.CustomerPhone)
                .MaximumLength(50);

            RuleFor(request => request.DeliveryAddress)
                .MaximumLength(500);

            RuleFor(request => request.Items)
                .NotEmpty()
                .WithMessage("Order must contain at least one item.");

            RuleForEach(request => request.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(x => x.MenuItemId)
                        .GreaterThan(0);

                    item.RuleFor(x => x.Quantity)
                        .GreaterThan(0);
                });
        }
    }
}
