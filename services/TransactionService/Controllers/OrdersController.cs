using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TransactionService.Models;
using TransactionService.Services;

namespace TransactionService.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    private string GetUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("sub")?.Value 
            ?? "guest"; // Allow guest users
    }

    private string? GetUserIdOrNull()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return null;
        
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("sub")?.Value;
    }

    /// <summary>
    /// Create a new order with saga-based transaction processing
    /// Supports both authenticated users and guest checkout
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderResponse>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (!request.Items.Any())
        {
            return BadRequest("Order must contain at least one item");
        }

        try
        {
            // Support both authenticated and guest checkout
            var userId = GetUserIdOrNull() ?? $"guest_{Guid.NewGuid():N}";
            var order = await _orderService.CreateOrderAsync(userId, request);
            
            var response = MapToResponse(order);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Order creation failed due to business rule violation");
            return BadRequest(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Order creation failed");
            return StatusCode(500, new { Error = "Order processing failed. Please try again." });
        }
    }

    /// <summary>
    /// Get order by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> GetOrder(Guid id)
    {
        var userId = GetUserId();
        var order = await _orderService.GetOrderAsync(id, userId);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(order));
    }

    /// <summary>
    /// Get all orders for the authenticated user
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<OrderResponse>>> GetOrders(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10)
    {
        var userId = GetUserId();
        var orders = await _orderService.GetUserOrdersAsync(userId, page, pageSize);
        
        var response = orders.Select(MapToResponse).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Cancel an order
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> CancelOrder(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var order = await _orderService.CancelOrderAsync(id, userId);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(MapToResponse(order));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Get all orders (admin only)
    /// </summary>
    [HttpGet("admin/all")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(List<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<OrderResponse>>> GetAllOrders(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var orders = await _orderService.GetAllOrdersAsync(status, page, pageSize);
        var response = orders.Select(MapToResponse).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Get order statistics (admin or for current user)
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(OrderStats), StatusCodes.Status200OK)]
    public async Task<ActionResult<OrderStats>> GetOrderStats([FromQuery] bool allUsers = false)
    {
        var userId = allUsers && User.IsInRole("Admin") ? null : GetUserId();
        var stats = await _orderService.GetOrderStatsAsync(userId);
        return Ok(stats);
    }

    /// <summary>
    /// Update order status (admin only)
    /// </summary>
    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> UpdateOrderStatus(
        Guid id, 
        [FromBody] UpdateOrderStatusRequest request)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var status))
        {
            return BadRequest("Invalid order status");
        }

        var order = await _orderService.UpdateOrderStatusAsync(id, status);
        
        if (order == null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(order));
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            UserId = order.UserId,
            CustomerEmail = order.ShippingAddress?.FullName ?? order.UserId,
            Status = order.Status.ToString(),
            Items = order.Items.Select(i => new OrderItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ProductImage = i.ProductImage,
                VariantName = i.VariantName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                TotalPrice = i.TotalPrice
            }).ToList(),
            Subtotal = order.Subtotal,
            Tax = order.Tax,
            ShippingCost = order.ShippingCost,
            Discount = order.Discount,
            Total = order.Total,
            ShippingAddress = order.ShippingAddress != null ? new ShippingAddressResponse
            {
                FullName = order.ShippingAddress.FullName,
                AddressLine1 = order.ShippingAddress.AddressLine1,
                AddressLine2 = order.ShippingAddress.AddressLine2,
                City = order.ShippingAddress.City,
                State = order.ShippingAddress.State,
                PostalCode = order.ShippingAddress.PostalCode,
                Country = order.ShippingAddress.Country,
                Phone = order.ShippingAddress.Phone
            } : null,
            PaymentInfo = order.PaymentInfo != null ? new PaymentInfoResponse
            {
                PaymentMethod = order.PaymentInfo.PaymentMethod,
                CardLast4 = order.PaymentInfo.CardLast4,
                CardBrand = order.PaymentInfo.CardBrand,
                PaymentStatus = order.PaymentInfo.PaymentStatus.ToString()
            } : null,
            CreatedAt = order.CreatedAt,
            CompletedAt = order.CompletedAt
        };
    }
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
