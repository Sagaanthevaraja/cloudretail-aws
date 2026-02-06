using System.Text.Json;
using TransactionService.Models;

namespace TransactionService.Saga;

/// <summary>
/// Saga Orchestrator for Order Processing (Requirement 6)
/// Implements the Saga pattern for distributed transactions across microservices
/// </summary>
public interface IOrderSagaOrchestrator
{
    Task<Order> ExecuteSagaAsync(Order order, CancellationToken cancellationToken = default);
    Task CompensateAsync(Order order, CancellationToken cancellationToken = default);
}

public class OrderSagaOrchestrator : IOrderSagaOrchestrator
{
    private readonly IInventoryService _inventoryService;
    private readonly IPaymentService _paymentService;
    private readonly IShipmentService _shipmentService;
    private readonly INotificationService _notificationService;
    private readonly IServiceBusPublisher _serviceBusPublisher;
    private readonly ILogger<OrderSagaOrchestrator> _logger;

    public OrderSagaOrchestrator(
        IInventoryService inventoryService,
        IPaymentService paymentService,
        IShipmentService shipmentService,
        INotificationService notificationService,
        IServiceBusPublisher serviceBusPublisher,
        ILogger<OrderSagaOrchestrator> logger)
    {
        _inventoryService = inventoryService;
        _paymentService = paymentService;
        _shipmentService = shipmentService;
        _notificationService = notificationService;
        _serviceBusPublisher = serviceBusPublisher;
        _logger = logger;
    }

    public async Task<Order> ExecuteSagaAsync(Order order, CancellationToken cancellationToken = default)
    {
        order.SagaCorrelationId = Guid.NewGuid().ToString();
        _logger.LogInformation("Starting order saga {CorrelationId} for order {OrderId}", 
            order.SagaCorrelationId, order.Id);

        try
        {
            // Step 1: Reserve Inventory
            order.SagaState = SagaState.NotStarted;
            await ReserveInventoryAsync(order, cancellationToken);
            order.SagaState = SagaState.InventoryReserved;
            
            _logger.LogInformation("Saga {CorrelationId}: Inventory reserved", order.SagaCorrelationId);

            // Step 2: Authorize Payment
            await AuthorizePaymentAsync(order, cancellationToken);
            order.SagaState = SagaState.PaymentAuthorized;
            
            _logger.LogInformation("Saga {CorrelationId}: Payment authorized", order.SagaCorrelationId);

            // Step 3: Capture Payment
            await CapturePaymentAsync(order, cancellationToken);
            order.SagaState = SagaState.PaymentCaptured;
            
            _logger.LogInformation("Saga {CorrelationId}: Payment captured", order.SagaCorrelationId);

            // Step 4: Confirm Order
            order.Status = OrderStatus.Confirmed;
            order.SagaState = SagaState.OrderConfirmed;
            
            _logger.LogInformation("Saga {CorrelationId}: Order confirmed", order.SagaCorrelationId);

            // Step 5: Create Shipment
            await CreateShipmentAsync(order, cancellationToken);
            order.SagaState = SagaState.ShipmentCreated;
            
            _logger.LogInformation("Saga {CorrelationId}: Shipment created", order.SagaCorrelationId);

            // Step 6: Send Notifications
            await SendOrderConfirmationAsync(order, cancellationToken);
            
            // Saga completed successfully
            order.SagaState = SagaState.Completed;
            order.Status = OrderStatus.Processing;
            order.CompletedAt = DateTime.UtcNow;
            
            // Publish success event
            await _serviceBusPublisher.PublishOrderCompletedEventAsync(order);
            
            _logger.LogInformation("Saga {CorrelationId}: Completed successfully", order.SagaCorrelationId);
            
            return order;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Saga {CorrelationId}: Failed at state {State}", 
                order.SagaCorrelationId, order.SagaState);
            
            order.FailureReason = ex.Message;
            
            // Execute compensating transactions
            await CompensateAsync(order, cancellationToken);
            
            throw;
        }
    }

    public async Task CompensateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("Saga {CorrelationId}: Starting compensation from state {State}", 
            order.SagaCorrelationId, order.SagaState);

        try
        {
            // Compensate in reverse order based on current state
            switch (order.SagaState)
            {
                case SagaState.ShipmentCreated:
                    await CancelShipmentAsync(order, cancellationToken);
                    goto case SagaState.OrderConfirmed;

                case SagaState.OrderConfirmed:
                case SagaState.PaymentCaptured:
                    order.SagaState = SagaState.CompensatingPayment;
                    await RefundPaymentAsync(order, cancellationToken);
                    goto case SagaState.PaymentAuthorized;

                case SagaState.PaymentAuthorized:
                    order.SagaState = SagaState.CompensatingPayment;
                    await VoidPaymentAuthorizationAsync(order, cancellationToken);
                    goto case SagaState.InventoryReserved;

                case SagaState.InventoryReserved:
                    order.SagaState = SagaState.CompensatingInventory;
                    await ReleaseInventoryAsync(order, cancellationToken);
                    break;
            }

            order.SagaState = SagaState.Failed;
            order.Status = OrderStatus.Failed;
            
            // Send failure notification
            await SendOrderFailureNotificationAsync(order, cancellationToken);
            
            // Publish failure event
            await _serviceBusPublisher.PublishOrderFailedEventAsync(order);
            
            _logger.LogInformation("Saga {CorrelationId}: Compensation completed", order.SagaCorrelationId);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Saga {CorrelationId}: Compensation failed - manual intervention required", 
                order.SagaCorrelationId);
            
            // In production, this would trigger alerts and manual intervention workflows
            order.SagaState = SagaState.Failed;
            order.Status = OrderStatus.Failed;
            order.FailureReason = $"Compensation failed: {ex.Message}";
        }
    }

    #region Saga Steps

    private async Task ReserveInventoryAsync(Order order, CancellationToken cancellationToken)
    {
        foreach (var item in order.Items)
        {
            var reserved = await _inventoryService.ReserveInventoryAsync(
                item.ProductId, 
                item.Quantity, 
                order.SagaCorrelationId!,
                cancellationToken);
            
            if (!reserved)
            {
                throw new InvalidOperationException($"Failed to reserve inventory for product {item.ProductId}");
            }
        }
    }

    private async Task AuthorizePaymentAsync(Order order, CancellationToken cancellationToken)
    {
        var result = await _paymentService.AuthorizePaymentAsync(
            order.Total,
            order.PaymentInfo!,
            order.SagaCorrelationId!,
            cancellationToken);

        if (!result.Success)
        {
            throw new InvalidOperationException($"Payment authorization failed: {result.ErrorMessage}");
        }

        order.PaymentInfo!.TransactionId = result.TransactionId;
        order.PaymentInfo.PaymentStatus = PaymentStatus.Authorized;
    }

    private async Task CapturePaymentAsync(Order order, CancellationToken cancellationToken)
    {
        var result = await _paymentService.CapturePaymentAsync(
            order.PaymentInfo!.TransactionId!,
            order.Total,
            cancellationToken);

        if (!result.Success)
        {
            throw new InvalidOperationException($"Payment capture failed: {result.ErrorMessage}");
        }

        order.PaymentInfo!.PaymentStatus = PaymentStatus.Captured;
    }

    private async Task CreateShipmentAsync(Order order, CancellationToken cancellationToken)
    {
        await _shipmentService.CreateShipmentAsync(
            order.Id,
            order.ShippingAddress!,
            order.Items,
            cancellationToken);
    }

    private async Task SendOrderConfirmationAsync(Order order, CancellationToken cancellationToken)
    {
        await _notificationService.SendOrderConfirmationAsync(
            order.UserId,
            order,
            cancellationToken);
    }

    #endregion

    #region Compensating Actions

    private async Task ReleaseInventoryAsync(Order order, CancellationToken cancellationToken)
    {
        foreach (var item in order.Items)
        {
            try
            {
                await _inventoryService.ReleaseInventoryAsync(
                    item.ProductId,
                    item.Quantity,
                    order.SagaCorrelationId!,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to release inventory for product {ProductId}", item.ProductId);
            }
        }
    }

    private async Task VoidPaymentAuthorizationAsync(Order order, CancellationToken cancellationToken)
    {
        if (order.PaymentInfo?.TransactionId != null)
        {
            await _paymentService.VoidAuthorizationAsync(
                order.PaymentInfo.TransactionId,
                cancellationToken);
        }
    }

    private async Task RefundPaymentAsync(Order order, CancellationToken cancellationToken)
    {
        if (order.PaymentInfo?.TransactionId != null && 
            order.PaymentInfo.PaymentStatus == PaymentStatus.Captured)
        {
            await _paymentService.RefundPaymentAsync(
                order.PaymentInfo.TransactionId,
                order.Total,
                cancellationToken);
            
            order.PaymentInfo.PaymentStatus = PaymentStatus.Refunded;
        }
    }

    private async Task CancelShipmentAsync(Order order, CancellationToken cancellationToken)
    {
        await _shipmentService.CancelShipmentAsync(order.Id, cancellationToken);
    }

    private async Task SendOrderFailureNotificationAsync(Order order, CancellationToken cancellationToken)
    {
        await _notificationService.SendOrderFailureNotificationAsync(
            order.UserId,
            order,
            order.FailureReason ?? "Order processing failed",
            cancellationToken);
    }

    #endregion
}
