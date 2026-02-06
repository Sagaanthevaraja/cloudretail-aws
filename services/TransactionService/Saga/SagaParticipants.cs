using System.Text.Json;
using Polly;
using Polly.Retry;
using TransactionService.Models;

namespace TransactionService.Saga;

/// <summary>
/// Mock implementations for saga participants
/// In production, these would call actual microservices
/// </summary>

public class HttpInventoryService : IInventoryService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpInventoryService> _logger;
    private readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;

    public HttpInventoryService(HttpClient httpClient, ILogger<HttpInventoryService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        // Retry policy with exponential backoff
        _retryPolicy = Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .OrResult(r => !r.IsSuccessStatusCode && r.StatusCode != System.Net.HttpStatusCode.BadRequest)
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning("Retry {RetryCount} for inventory operation after {Delay}ms", 
                        retryCount, timespan.TotalMilliseconds);
                });
    }

    public async Task<bool> ReserveInventoryAsync(string productId, int quantity, string correlationId, CancellationToken cancellationToken = default)
    {
        // For demo/development: Always return success
        // In production, this would call the actual inventory service
        _logger.LogInformation("Reserving inventory for product {ProductId}, quantity {Quantity}, correlation {CorrelationId}", 
            productId, quantity, correlationId);
        
        await Task.Delay(50, cancellationToken); // Simulate network latency
        return true;
    }

    public async Task<bool> ReleaseInventoryAsync(string productId, int quantity, string correlationId, CancellationToken cancellationToken = default)
    {
        // For demo/development: Always return success
        _logger.LogInformation("Releasing inventory for product {ProductId}, quantity {Quantity}, correlation {CorrelationId}", 
            productId, quantity, correlationId);
        
        await Task.Delay(50, cancellationToken); // Simulate network latency
        return true;
    }

    public async Task<bool> CheckAvailabilityAsync(string productId, int quantity, CancellationToken cancellationToken = default)
    {
        // For demo/development: Always return available
        _logger.LogInformation("Checking availability for product {ProductId}, quantity {Quantity}", productId, quantity);
        
        await Task.Delay(20, cancellationToken); // Simulate network latency
        return true;
    }
}

public class HttpPaymentService : IPaymentService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpPaymentService> _logger;

    public HttpPaymentService(HttpClient httpClient, ILogger<HttpPaymentService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<PaymentResult> AuthorizePaymentAsync(decimal amount, PaymentInfo paymentInfo, string correlationId, CancellationToken cancellationToken = default)
    {
        try
        {
            // In production, this would call a payment gateway (Stripe, Azure Payment Services, etc.)
            await Task.Delay(100, cancellationToken); // Simulate API call
            
            _logger.LogInformation("Payment authorized for {Amount}", amount);
            
            return new PaymentResult
            {
                Success = true,
                TransactionId = $"txn_{Guid.NewGuid():N}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payment authorization failed");
            return new PaymentResult { Success = false, ErrorMessage = ex.Message };
        }
    }

    public async Task<PaymentResult> CapturePaymentAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);
        _logger.LogInformation("Payment captured for transaction {TransactionId}", transactionId);
        return new PaymentResult { Success = true, TransactionId = transactionId };
    }

    public async Task<PaymentResult> VoidAuthorizationAsync(string transactionId, CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);
        _logger.LogInformation("Authorization voided for transaction {TransactionId}", transactionId);
        return new PaymentResult { Success = true, TransactionId = transactionId };
    }

    public async Task<PaymentResult> RefundPaymentAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);
        _logger.LogInformation("Payment refunded for transaction {TransactionId}", transactionId);
        return new PaymentResult { Success = true, TransactionId = transactionId };
    }
}

public class HttpShipmentService : IShipmentService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpShipmentService> _logger;

    public HttpShipmentService(HttpClient httpClient, ILogger<HttpShipmentService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> CreateShipmentAsync(Guid orderId, ShippingAddress address, List<OrderItem> items, CancellationToken cancellationToken = default)
    {
        await Task.Delay(100, cancellationToken);
        var trackingNumber = $"SHIP{DateTime.UtcNow:yyyyMMdd}{orderId.ToString()[..8].ToUpper()}";
        _logger.LogInformation("Shipment created for order {OrderId} with tracking {TrackingNumber}", orderId, trackingNumber);
        return trackingNumber;
    }

    public async Task<bool> CancelShipmentAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);
        _logger.LogInformation("Shipment cancelled for order {OrderId}", orderId);
        return true;
    }

    public async Task<ShipmentStatus> GetShipmentStatusAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);
        return new ShipmentStatus
        {
            Status = "Processing",
            TrackingNumber = $"SHIP{DateTime.UtcNow:yyyyMMdd}{orderId.ToString()[..8].ToUpper()}",
            Carrier = "FedEx",
            EstimatedDelivery = DateTime.UtcNow.AddDays(5)
        };
    }
}

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendOrderConfirmationAsync(string userId, Order order, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending order confirmation to user {UserId} for order {OrderNumber}", userId, order.OrderNumber);
        // In production: Send email via Azure Communication Services or SendGrid
        return Task.CompletedTask;
    }

    public Task SendOrderFailureNotificationAsync(string userId, Order order, string reason, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending order failure notification to user {UserId}: {Reason}", userId, reason);
        return Task.CompletedTask;
    }

    public Task SendShipmentUpdateAsync(string userId, Order order, string trackingNumber, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending shipment update to user {UserId}: tracking {TrackingNumber}", userId, trackingNumber);
        return Task.CompletedTask;
    }
}
