using MediatR;
using RestaurantManagementSystem.Application.DTOs.MenuItems;

namespace RestaurantManagementSystem.Application.Features.MenuItems.Queries
{
    public record GetAvailableMenuItemsQuery
        : IRequest<IReadOnlyList<MenuItemDto>>;
}
