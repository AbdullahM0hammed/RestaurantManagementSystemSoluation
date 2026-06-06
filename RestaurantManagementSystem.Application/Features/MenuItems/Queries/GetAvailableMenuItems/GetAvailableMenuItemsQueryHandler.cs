using MediatR;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.DTOs.MenuItems;

namespace RestaurantManagementSystem.Application.Features.MenuItems.Queries.GetAvailableMenuItems
{
    public class GetAvailableMenuItemsQueryHandler: IRequestHandler<GetAvailableMenuItemsQuery, IReadOnlyList<MenuItemDto>>
    {
        private readonly IMenuItemService _menuItemService;
        public GetAvailableMenuItemsQueryHandler(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }
        public async Task<IReadOnlyList<MenuItemDto>> Handle(
            GetAvailableMenuItemsQuery request,
            CancellationToken cancellationToken)
        {
            return await _menuItemService.GetAvailableAsync(cancellationToken);
        }
    }
}
