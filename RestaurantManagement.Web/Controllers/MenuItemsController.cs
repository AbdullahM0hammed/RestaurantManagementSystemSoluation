using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.Common.Pagination;
using RestaurantManagementSystem.Application.Common.Security;
using RestaurantManagementSystem.Application.DTOs.MenuItems;
using RestaurantManagementSystem.Application.Features.MenuItems.Queries;

namespace RestaurantManagement.Web.Controllers
{
    [ApiController]
    [Route("api/menu-items")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;

        public MenuItemsController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var menuItems = await _menuItemService.GetAllAsync(cancellationToken);

            return Ok(menuItems);
        }

        [HttpGet("available")]
        public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetAvailable(
            CancellationToken cancellationToken)
        {
            var menuItems = await _menuItemService.GetAvailableAsync(cancellationToken);

            return Ok(menuItems);
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<MenuItemDto>>> Search(
            [FromQuery] MenuItemQueryParameters queryParameters,
            CancellationToken cancellationToken)
        {
            var result = await _menuItemService.GetPagedAsync(
                queryParameters,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("category/{categoryId:int}")]
        public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetByCategoryId(
            int categoryId,
            CancellationToken cancellationToken)
        {
            var menuItems = await _menuItemService.GetByCategoryIdAsync(
                categoryId,
                cancellationToken);

            return Ok(menuItems);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MenuItemDto>> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var menuItem = await _menuItemService.GetByIdAsync(id, cancellationToken);

            return Ok(menuItem);
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        [HttpPost]
        public async Task<ActionResult<MenuItemDto>> Create(
            CreateMenuItemRequest request,
            CancellationToken cancellationToken)
        {
            var menuItem = await _menuItemService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = menuItem.Id },
                menuItem);
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateMenuItemRequest request,
            CancellationToken cancellationToken)
        {
            await _menuItemService.UpdateAsync(id, request, cancellationToken);

            return NoContent();
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            await _menuItemService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }

    #region Using CQRS
    //[ApiController]
    //[Route("api/menu-items")]
    //public class MenuItemsController : ControllerBase
    //{
    //    private readonly IMenuItemService _menuItemService;
    //    private readonly ISender _sender;

    //    public MenuItemsController(
    //        IMenuItemService menuItemService,
    //        ISender sender)
    //    {
    //        _menuItemService = menuItemService;
    //        _sender = sender;
    //    }

    //    [HttpGet]
    //    public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetAll(
    //        CancellationToken cancellationToken)
    //    {
    //        var menuItems = await _menuItemService.GetAllAsync(cancellationToken);

    //        return Ok(menuItems);
    //    }

    //    [HttpGet("available")]
    //    public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetAvailable(
    //        CancellationToken cancellationToken)
    //    {
    //        var query = new GetAvailableMenuItemsQuery();

    //        var menuItems = await _sender.Send(query, cancellationToken);

    //        return Ok(menuItems);
    //    }

    //    [HttpGet("category/{categoryId:int}")]
    //    public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetByCategoryId(
    //        int categoryId,
    //        CancellationToken cancellationToken)
    //    {
    //        var menuItems = await _menuItemService.GetByCategoryIdAsync(categoryId, cancellationToken);

    //        return Ok(menuItems);
    //    }

    //    [HttpGet("{id:int}")]
    //    public async Task<ActionResult<MenuItemDto>> GetById(
    //        int id,
    //        CancellationToken cancellationToken)
    //    {
    //        var menuItem = await _menuItemService.GetByIdAsync(id, cancellationToken);

    //        return Ok(menuItem);
    //    }

    //    [HttpPost]
    //    public async Task<ActionResult<MenuItemDto>> Create(
    //        CreateMenuItemRequest request,
    //        CancellationToken cancellationToken)
    //    {
    //        var menuItem = await _menuItemService.CreateAsync(request, cancellationToken);

    //        return CreatedAtAction(
    //            nameof(GetById),
    //            new { id = menuItem.Id },
    //            menuItem);
    //    }

    //    [HttpPut("{id:int}")]
    //    public async Task<IActionResult> Update(
    //        int id,
    //        UpdateMenuItemRequest request,
    //        CancellationToken cancellationToken)
    //    {
    //        await _menuItemService.UpdateAsync(id, request, cancellationToken);

    //        return NoContent();
    //    }

    //    [HttpDelete("{id:int}")]
    //    public async Task<IActionResult> Delete(
    //        int id,
    //        CancellationToken cancellationToken)
    //    {
    //        await _menuItemService.DeleteAsync(id, cancellationToken);

    //        return NoContent();
    //    }
    //} 
    #endregion
}
