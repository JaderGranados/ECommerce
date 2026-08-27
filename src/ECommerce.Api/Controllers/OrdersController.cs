using ECommerce.Api.Contracts.Orders;
using ECommerce.Application.Orders.AddOrderItem;
using ECommerce.Application.Orders.CreateOrder;
using ECommerce.Application.Orders.GetOrderById;
using ECommerce.Application.Orders.PayOrder;
using ECommerce.Application.Orders.SetShippingAddress;
using ECommerce.Application.Orders.ShipOrder;
using ECommerce.Application.Orders.SubmitOrder;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController(ISender sender, IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(
            request.CustomerId,
            request.Currency,
            request.Items
                .Select(item =>
                    new CreateOrderItemCommand(
                        item.ProductId,
                        item.ProductName,
                        item.UnitPrice,
                        item.Quantity))
                .ToList());

        var orderId = await sender.Send(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetOrder),
            new { orderId },
            new { orderId });
    }

    [HttpPost("{orderId:guid}/submit")]
    public async Task<IActionResult> SubmitOrder(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        var command =
             new SubmitOrderCommand(orderId);

        await sender.Send(
            command,
            cancellationToken);

        return NoContent();
    }

    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetOrder(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        var query = new GetOrderByIdQuery(orderId);

        var result = await mediator.Send(
            query,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{orderId:guid}/pay")]
    public async Task<IActionResult> Pay(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        await mediator.Send(
            new PayOrderCommand(orderId),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{orderId:guid}/ship")]
    public async Task<IActionResult> Ship(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        await mediator.Send(
            new ShipOrderCommand(orderId),
            cancellationToken);

        return NoContent();
    }

    [HttpPut("{orderId:guid}/shipping-address")]
    public async Task<IActionResult> SetShippingAddress(
        [FromRoute] Guid orderId,
        [FromBody] SetShippingAddressCommand command,
        CancellationToken cancellationToken)
    {
        command.OrderId = orderId;
        await mediator.Send(
            command,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{orderId:guid}/items")]
    public async Task<IActionResult> AddItem(
        [FromRoute] Guid orderId,
        [FromBody] AddOrderItemCommand command,
        CancellationToken cancellationToken)
    {
        command.OrderId = orderId;

        await mediator.Send(
            command,
            cancellationToken);

        return NoContent();
    }
}