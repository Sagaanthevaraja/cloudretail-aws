using ShoppingCartService.Models;

namespace ShoppingCartService.Services;

public interface ICartService
{
    Task<ShoppingCart> GetCartAsync(string userId);
    Task<ShoppingCart> AddItemAsync(string userId, AddToCartRequest request);
    Task<ShoppingCart> UpdateItemQuantityAsync(string userId, UpdateCartItemRequest request);
    Task<ShoppingCart> RemoveItemAsync(string userId, string productId, string? variantId);
    Task<ShoppingCart> ApplyPromoCodeAsync(string userId, string promoCode);
    Task<ShoppingCart> RemovePromoCodeAsync(string userId);
    Task ClearCartAsync(string userId);
    Task<ShoppingCart> MergeCartsAsync(string userId, string guestCartId);
    Task<bool> SetCartExpirationAsync(string userId, TimeSpan expiration);
}
