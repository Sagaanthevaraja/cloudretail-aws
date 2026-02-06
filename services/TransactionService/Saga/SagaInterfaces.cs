using TransactionService.Models;

namespace TransactionService.Saga;

/// <summary>
/// Service interfaces for Saga participants
/// These would typically call other microservices via HTTP or message queues
/// </summary>

public interface IInventoryService
{
    Task<bool> ReserveInventoryAsync(string productId, int quantity, string correlationId, CancellationToken cancellationToken = default);
    Task<bool> ReleaseInventoryAsync(string productId, int quantity, string correlationId, CancellationToken cancellationToken = default);
    Task<bool> CheckAvailabilityAsync(string productId, int quantity, CancellationToken cancellationToken = default);
}

public interface IPaymentService
{
    Task<PaymentResult> AuthorizePaymentAsync(decimal amount, PaymentInfo paymentInfo, string correlationId, CancellationToken cancellationToken = default);
    Task<PaymentResult> CapturePaymentAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default);
    Task<PaymentResult> VoidAuthorizationAsync(string transactionId, CancellationToken cancellationToken = default);
    Task<PaymentResult> RefundPaymentAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default);
}

public interface IShipmentService
{
    Task<string> CreateShipmentAsync(Guid orderId, ShippingAddress address, List<OrderItem> items, CancellationToken cancellationToken = default);
    Task<bool> CancelShipmentAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<ShipmentStatus> GetShipmentStatusAsync(Guid orderId, CancellationToken cancellationToken = default);
}

public interface INotificationService
{
    Task SendOrderConfirmationAsync(string userId, Order order, CancellationToken cancellationToken = default);
    Task SendOrderFailureNotificationAsync(string userId, Order order, string reason, CancellationToken cancellationToken = default);
    Task SendShipmentUpdateAsync(string userId, Order order, string trackingNumber, CancellationToken cancellationToken = default);
}

public interface IServiceBusPublisher
{
    Task PublishOrderCompletedEventAsync(Order order);
    Task PublishOrderFailedEventAsync(Order order);
    Task PublishOrderStatusChangedEventAsync(Order order, OrderStatus previousStatus);
}

public class PaymentResult
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }
}

public class ShipmentStatus
{
    public string Status { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }
    public string? Carrier { get; set; }
    public DateTime? EstimatedDelivery { get; set; }
}
