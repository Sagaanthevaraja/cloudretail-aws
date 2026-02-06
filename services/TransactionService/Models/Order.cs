using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TransactionService.Models;

public class Order
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    public string OrderNumber { get; set; } = string.Empty;
    
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    
    public List<OrderItem> Items { get; set; } = new();
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Tax { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingCost { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }
    
    public string? PromoCode { get; set; }
    
    // Shipping Information
    public ShippingAddress? ShippingAddress { get; set; }
    
    // Payment Information
    public PaymentInfo? PaymentInfo { get; set; }
    
    // Saga tracking
    public SagaState SagaState { get; set; } = SagaState.NotStarted;
    public string? SagaCorrelationId { get; set; }
    public string? FailureReason { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}

public class OrderItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid OrderId { get; set; }
    
    [Required]
    public string ProductId { get; set; } = string.Empty;
    
    public string ProductName { get; set; } = string.Empty;
    
    public string? ProductImage { get; set; }
    
    public string? VariantId { get; set; }
    
    public string? VariantName { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
    
    public int Quantity { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }
}

[Owned]
public class ShippingAddress
{
    public string FullName { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

[Owned]
public class PaymentInfo
{
    public string PaymentMethod { get; set; } = string.Empty; // card, paypal, etc.
    public string? CardLast4 { get; set; }
    public string? CardBrand { get; set; }
    public string? TransactionId { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Processing,
    Shipped,
    Delivered,
    Cancelled,
    Refunded,
    Failed
}

public enum PaymentStatus
{
    Pending,
    Authorized,
    Captured,
    Failed,
    Refunded
}

public enum SagaState
{
    NotStarted,
    InventoryReserved,
    PaymentAuthorized,
    PaymentCaptured,
    OrderConfirmed,
    ShipmentCreated,
    Completed,
    CompensatingInventory,
    CompensatingPayment,
    Failed
}
