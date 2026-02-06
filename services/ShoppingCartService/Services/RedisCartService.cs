using System.Text.Json;
using ShoppingCartService.Models;
using StackExchange.Redis;

namespace ShoppingCartService.Services;

public class RedisCartService : ICartService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisCartService> _logger;
    private readonly IDatabase _database;
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromDays(30);
    
    // Promo codes configuration (in production, fetch from database)
    private readonly Dictionary<string, decimal> _promoCodes = new()
    {
        { "WELCOME10", 0.10m },
        { "SAVE20", 0.20m },
        { "VIP25", 0.25m },
        { "FREESHIP", 0m } // Free shipping handled separately
    };

    public RedisCartService(IConnectionMultiplexer redis, ILogger<RedisCartService> logger)
    {
        _redis = redis;
        _logger = logger;
        _database = redis.GetDatabase();
    }

    private string GetCartKey(string userId) => $"cart:{userId}";

    public async Task<ShoppingCart> GetCartAsync(string userId)
    {
        try
        {
            var key = GetCartKey(userId);
            var data = await _database.StringGetAsync(key);
            
            if (data.IsNullOrEmpty)
            {
                return new ShoppingCart { UserId = userId };
            }

            var cart = JsonSerializer.Deserialize<ShoppingCart>(data!);
            return cart ?? new ShoppingCart { UserId = userId };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cart for user {UserId}", userId);
            return new ShoppingCart { UserId = userId };
        }
    }

    public async Task<ShoppingCart> AddItemAsync(string userId, AddToCartRequest request)
    {
        var cart = await GetCartAsync(userId);
        
        // Check if item already exists
        var existingItem = cart.Items.FirstOrDefault(i => 
            i.ProductId == request.ProductId && 
            i.VariantId == request.VariantId);

        if (existingItem != null)
        {
            existingItem.Quantity += request.Quantity;
            existingItem.AddedAt = DateTime.UtcNow;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                ProductImage = request.ProductImage ?? string.Empty,
                UnitPrice = request.UnitPrice,
                Quantity = request.Quantity,
                VariantId = request.VariantId,
                VariantName = request.VariantName,
                AddedAt = DateTime.UtcNow
            });
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await SaveCartAsync(cart);
        
        _logger.LogInformation("Added item {ProductId} to cart for user {UserId}", 
            request.ProductId, userId);
        
        return cart;
    }

    public async Task<ShoppingCart> UpdateItemQuantityAsync(string userId, UpdateCartItemRequest request)
    {
        var cart = await GetCartAsync(userId);
        
        var item = cart.Items.FirstOrDefault(i => 
            i.ProductId == request.ProductId && 
            i.VariantId == request.VariantId);

        if (item == null)
        {
            throw new KeyNotFoundException($"Item {request.ProductId} not found in cart");
        }

        if (request.Quantity <= 0)
        {
            cart.Items.Remove(item);
        }
        else
        {
            item.Quantity = request.Quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await SaveCartAsync(cart);
        
        return cart;
    }

    public async Task<ShoppingCart> RemoveItemAsync(string userId, string productId, string? variantId)
    {
        var cart = await GetCartAsync(userId);
        
        var item = cart.Items.FirstOrDefault(i => 
            i.ProductId == productId && 
            i.VariantId == variantId);

        if (item != null)
        {
            cart.Items.Remove(item);
            cart.UpdatedAt = DateTime.UtcNow;
            await SaveCartAsync(cart);
            
            _logger.LogInformation("Removed item {ProductId} from cart for user {UserId}", 
                productId, userId);
        }
        
        return cart;
    }

    public async Task<ShoppingCart> ApplyPromoCodeAsync(string userId, string promoCode)
    {
        var cart = await GetCartAsync(userId);
        var code = promoCode.ToUpperInvariant();

        if (!_promoCodes.TryGetValue(code, out var discountRate))
        {
            throw new ArgumentException($"Invalid promo code: {promoCode}");
        }

        cart.PromoCode = code;
        cart.PromoDiscount = Math.Round(cart.Subtotal * discountRate, 2);
        cart.UpdatedAt = DateTime.UtcNow;
        
        await SaveCartAsync(cart);
        
        _logger.LogInformation("Applied promo code {PromoCode} for user {UserId}", 
            code, userId);
        
        return cart;
    }

    public async Task<ShoppingCart> RemovePromoCodeAsync(string userId)
    {
        var cart = await GetCartAsync(userId);
        
        cart.PromoCode = null;
        cart.PromoDiscount = 0;
        cart.UpdatedAt = DateTime.UtcNow;
        
        await SaveCartAsync(cart);
        
        return cart;
    }

    public async Task ClearCartAsync(string userId)
    {
        var key = GetCartKey(userId);
        await _database.KeyDeleteAsync(key);
        
        _logger.LogInformation("Cleared cart for user {UserId}", userId);
    }

    public async Task<ShoppingCart> MergeCartsAsync(string userId, string guestCartId)
    {
        var userCart = await GetCartAsync(userId);
        var guestCart = await GetCartAsync(guestCartId);

        foreach (var guestItem in guestCart.Items)
        {
            var existingItem = userCart.Items.FirstOrDefault(i => 
                i.ProductId == guestItem.ProductId && 
                i.VariantId == guestItem.VariantId);

            if (existingItem != null)
            {
                // Keep the higher quantity
                existingItem.Quantity = Math.Max(existingItem.Quantity, guestItem.Quantity);
            }
            else
            {
                userCart.Items.Add(guestItem);
            }
        }

        userCart.UpdatedAt = DateTime.UtcNow;
        await SaveCartAsync(userCart);
        
        // Clear the guest cart
        await ClearCartAsync(guestCartId);
        
        _logger.LogInformation("Merged guest cart {GuestCartId} into user cart {UserId}", 
            guestCartId, userId);
        
        return userCart;
    }

    public async Task<bool> SetCartExpirationAsync(string userId, TimeSpan expiration)
    {
        var key = GetCartKey(userId);
        return await _database.KeyExpireAsync(key, expiration);
    }

    private async Task SaveCartAsync(ShoppingCart cart)
    {
        var key = GetCartKey(cart.UserId);
        var data = JsonSerializer.Serialize(cart);
        
        await _database.StringSetAsync(key, data, _defaultExpiration);
    }
}
