using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.Common.Exceptions;
using RestaurantManagementSystem.Application.Common.Security;
using RestaurantManagementSystem.Application.DTOs.Orders;
using RestaurantManagementSystem.Application.Features.MenuItems.Queries.Commands.CreateOrder;
using RestaurantManagementSystem.Application.Features.MenuItems.Queries.GetOrderById;
using System.Security.Claims;

namespace RestaurantManagement.Web.Controllers
{

    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var order = await _orderService.GetByIdAsync(id, cancellationToken);

            return Ok(order);
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetMyOrders(
            CancellationToken cancellationToken)
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(customerId))
                throw new BadRequestException("User id was not found in token.");

            var orders = await _orderService.GetByCustomerIdAsync(
                customerId,
                cancellationToken);

            return Ok(orders);
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetByCustomerId(
            string customerId,
            CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetByCustomerIdAsync(
                customerId,
                cancellationToken);

            return Ok(orders);
        }

        /// <summary>
        /// Creates a new order for the logged-in user.
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create(
            CreateOrderRequest request,
            CancellationToken cancellationToken)
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var customerName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrWhiteSpace(customerId))
                throw new BadRequestException("User id was not found in token.");

            if (string.IsNullOrWhiteSpace(customerName))
                customerName = User.FindFirstValue(ClaimTypes.Email) ?? "Unknown User";

            var order = await _orderService.CreateAsync(
                request,
                customerId,
                customerName,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = order.Id },
                order);
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            UpdateOrderStatusRequest request,
            CancellationToken cancellationToken)
        {
            await _orderService.UpdateStatusAsync(id, request, cancellationToken);

            return NoContent();
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            await _orderService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }

    #region Using CQRS

    //[ApiController]
    //[Route("api/orders")]
    //public class OrdersController : ControllerBase
    //{
    //    private readonly IOrderService _orderService;
    //    private readonly ISender _sender;

    //    public OrdersController(
    //        IOrderService orderService,
    //        ISender sender)
    //    {
    //        _orderService = orderService;
    //        _sender = sender;
    //    }

    //    [HttpGet("{id:int}")]
    //    public async Task<ActionResult<OrderDto>> GetById(
    //        int id,
    //        CancellationToken cancellationToken)
    //    {
    //        var query = new GetOrderByIdQuery(id);

    //        var order = await _sender.Send(query, cancellationToken);

    //        return Ok(order);
    //    }

    //    [HttpGet("customer/{customerId}")]
    //    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetByCustomerId(
    //        string customerId,
    //        CancellationToken cancellationToken)
    //    {
    //        var orders = await _orderService.GetByCustomerIdAsync(customerId, cancellationToken);

    //        return Ok(orders);
    //    }

    //    [HttpPost]
    //    public async Task<ActionResult<OrderDto>> Create(
    //        CreateOrderRequest request,
    //        CancellationToken cancellationToken)
    //    {
    //        var command = new CreateOrderCommand(request);

    //        var order = await _sender.Send(command, cancellationToken);

    //        return CreatedAtAction(
    //            nameof(GetById),
    //            new { id = order.Id },
    //            order);
    //    }

    //    [HttpPatch("{id:int}/status")]
    //    public async Task<IActionResult> UpdateStatus(
    //        int id,
    //        UpdateOrderStatusRequest request,
    //        CancellationToken cancellationToken)
    //    {
    //        await _orderService.UpdateStatusAsync(id, request, cancellationToken);

    //        return NoContent();
    //    }

    //    [HttpDelete("{id:int}")]
    //    public async Task<IActionResult> Delete(
    //        int id,
    //        CancellationToken cancellationToken)
    //    {
    //        await _orderService.DeleteAsync(id, cancellationToken);

    //        return NoContent();
    //    }
    //} 
    #endregion
}
