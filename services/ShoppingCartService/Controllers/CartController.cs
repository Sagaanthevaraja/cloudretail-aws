using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingCartService.Models;
using ShoppingCartService.Services;
using System.Security.Claims;

namespace ShoppingCartService.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<CartController> _logger;

    public CartController(
        ICartService cartService, 
        IEventPublisher eventPublisher,
        ILogger<CartController> logger)
    {
        _cartService = cartService;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    private string GetUserId()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? User.FindFirst("sub")?.Value 
                ?? throw new UnauthorizedAccessException("User ID not found in claims");
        }
        
        // For anonymous users, use session ID from header or generate one
        var sessionId = Request.Headers["X-Session-Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(sessionId))
        {
            sessionId = $"guest_{Guid.NewGuid():N}";
            Response.Headers.Append("X-Session-Id", sessionId);
        }
        
        return sessionId;
    }

    /// <summary>
    /// Get the current user's shopping cart
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ShoppingCart), StatusCodes.Status200OK)]
    public async Task<ActionResult<ShoppingCart>> GetCart()
    {
        var userId = GetUserId();
        var cart = await _cartService.GetCartAsync(userId);
        return Ok(cart);
    }

    /// <summary>
    /// Add an item to the cart
    /// </summary>
    [HttpPost("items")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ShoppingCart), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShoppingCart>> AddItem([FromBody] AddToCartRequest request)
    {
        if (string.IsNullOrEmpty(request.ProductId))
        {
            return BadRequest("ProductId is required");
        }

        if (request.Quantity <= 0)
        {
            return BadRequest("Quantity must be greater than 0");
        }

        var userId = GetUserId();
        var cart = await _cartService.AddItemAsync(userId, request);
        
        // Publish event for event-driven architecture (Requirement 5)
        await _eventPublisher.PublishCartUpdatedEventAsync(userId, new { cart.Items.Count, cart.Total });
        
        return Ok(cart);
    }

    /// <summary>
    /// Update item quantity in cart
    /// </summary>
    [HttpPut("items")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ShoppingCart), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ShoppingCart>> UpdateItemQuantity([FromBody] UpdateCartItemRequest request)
    {
        try
        {
            var userId = GetUserId();
            var cart = await _cartService.UpdateItemQuantityAsync(userId, request);
            
            await _eventPublisher.PublishCartUpdatedEventAsync(userId, new { cart.Items.Count, cart.Total });
            
            return Ok(cart);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Remove an item from the cart
    /// </summary>
    [HttpDelete("items/{productId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ShoppingCart), StatusCodes.Status200OK)]
    public async Task<ActionResult<ShoppingCart>> RemoveItem(
        string productId, 
        [FromQuery] string? variantId = null)
    {
        var userId = GetUserId();
        var cart = await _cartService.RemoveItemAsync(userId, productId, variantId);
        
        await _eventPublisher.PublishCartUpdatedEventAsync(userId, new { cart.Items.Count, cart.Total });
        
        return Ok(cart);
    }

    /// <summary>
    /// Apply a promo code to the cart
    /// </summary>
    [HttpPost("promo")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ShoppingCart), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShoppingCart>> ApplyPromoCode([FromBody] ApplyPromoRequest request)
    {
        try
        {
            var userId = GetUserId();
            var cart = await _cartService.ApplyPromoCodeAsync(userId, request.PromoCode);
            return Ok(cart);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Remove promo code from cart
    /// </summary>
    [HttpDelete("promo")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ShoppingCart), StatusCodes.Status200OK)]
    public async Task<ActionResult<ShoppingCart>> RemovePromoCode()
    {
        var userId = GetUserId();
        var cart = await _cartService.RemovePromoCodeAsync(userId);
        return Ok(cart);
    }

    /// <summary>
    /// Clear the entire cart
    /// </summary>
    [HttpDelete]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ClearCart()
    {
        var userId = GetUserId();
        await _cartService.ClearCartAsync(userId);
        return NoContent();
    }

    /// <summary>
    /// Merge guest cart into authenticated user's cart
    /// </summary>
    [HttpPost("merge")]
    [Authorize]
    [ProducesResponseType(typeof(ShoppingCart), StatusCodes.Status200OK)]
    public async Task<ActionResult<ShoppingCart>> MergeCarts([FromBody] CartMergeRequest request)
    {
        var userId = GetUserId();
        var cart = await _cartService.MergeCartsAsync(userId, request.GuestCartId);
        return Ok(cart);
    }

    /// <summary>
    /// Initiate checkout process - notifies other services
    /// </summary>
    [HttpPost("checkout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InitiateCheckout()
    {
        var userId = GetUserId();
        var cart = await _cartService.GetCartAsync(userId);

        if (!cart.Items.Any())
        {
            return BadRequest("Cart is empty");
        }

        // Publish checkout event for transaction service to pick up
        await _eventPublisher.PublishCheckoutInitiatedEventAsync(userId, new
        {
            CartId = cart.UserId,
            Items = cart.Items,
            Subtotal = cart.Subtotal,
            Tax = cart.Tax,
            PromoDiscount = cart.PromoDiscount,
            Total = cart.Total,
            PromoCode = cart.PromoCode
        });

        return Ok(new { Message = "Checkout initiated", CartId = cart.UserId });
    }

    /// <summary>
    /// Get cart summary (minimal data for header display)
    /// </summary>
    [HttpGet("summary")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCartSummary()
    {
        var userId = GetUserId();
        var cart = await _cartService.GetCartAsync(userId);
        
        return Ok(new
        {
            ItemCount = cart.ItemCount,
            Total = cart.Total,
            HasItems = cart.Items.Any()
        });
    }
}
