using FluentValidation;
using RestaurantManagementSystem.Application.DTOs.MenuItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Common.Validation.MenuItems
{
    public class UpdateMenuItemRequestValidator : AbstractValidator<UpdateMenuItemRequest>
    {
        public UpdateMenuItemRequestValidator()
        {
            RuleFor(request => request.Id)
                .GreaterThan(0);

            RuleFor(request => request.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(request => request.Description)
                .MaximumLength(1000);

            RuleFor(request => request.Price)
                .GreaterThan(0);

            RuleFor(request => request.ImageUrl)
                .MaximumLength(1000);

            RuleFor(request => request.CategoryId)
                .GreaterThan(0);
        }
    }
}
