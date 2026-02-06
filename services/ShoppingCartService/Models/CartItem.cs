namespace ShoppingCartService.Models;

public class CartItem
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string? VariantId { get; set; }
    public string? VariantName { get; set; }
    public decimal Discount { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public decimal TotalPrice => (UnitPrice - Discount) * Quantity;
}

public class ShoppingCart
{
    public string UserId { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = new();
    public string? PromoCode { get; set; }
    public decimal PromoDiscount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }

    public decimal Subtotal => Items.Sum(i => i.TotalPrice);
    public decimal TaxRate => 0.08m; // 8% tax
    public decimal Tax => Math.Round(Subtotal * TaxRate, 2);
    public decimal Total => Subtotal - PromoDiscount + Tax;
    public int ItemCount => Items.Sum(i => i.Quantity);
}

public class AddToCartRequest
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public string? VariantId { get; set; }
    public string? VariantName { get; set; }
}

public class UpdateCartItemRequest
{
    public string ProductId { get; set; } = string.Empty;
    public string? VariantId { get; set; }
    public int Quantity { get; set; }
}

public class ApplyPromoRequest
{
    public string PromoCode { get; set; } = string.Empty;
}

public class CartMergeRequest
{
    public string GuestCartId { get; set; } = string.Empty;
}
