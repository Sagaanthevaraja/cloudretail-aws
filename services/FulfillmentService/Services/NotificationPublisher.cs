using System.Text.Json;
using FulfillmentService.Models;

namespace FulfillmentService.Services;

/// <summary>
/// Interface for publishing fulfillment events for event-driven architecture (Requirement 5)
/// These events can trigger AWS Lambda functions for serverless processing (Requirement 7)
/// </summary>
public interface INotificationPublisher
{
    Task PublishShipmentCreatedAsync(Shipment shipment);
    Task PublishShipmentStatusChangedAsync(Shipment shipment, ShipmentStatus previousStatus);
    Task PublishDeliveryNotificationAsync(Shipment shipment);
}

// Fallback publisher when AWS SNS is not configured
public class NullNotificationPublisher : INotificationPublisher
{
    private readonly ILogger<NullNotificationPublisher> _logger;

    public NullNotificationPublisher(ILogger<NullNotificationPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishShipmentCreatedAsync(Shipment shipment)
    {
        _logger.LogDebug("NullPublisher: ShipmentCreated for {TrackingNumber}", shipment.TrackingNumber);
        return Task.CompletedTask;
    }

    public Task PublishShipmentStatusChangedAsync(Shipment shipment, ShipmentStatus previousStatus)
    {
        _logger.LogDebug("NullPublisher: ShipmentStatusChanged for {TrackingNumber}", shipment.TrackingNumber);
        return Task.CompletedTask;
    }

    public Task PublishDeliveryNotificationAsync(Shipment shipment)
    {
        _logger.LogDebug("NullPublisher: PackageDelivered for {TrackingNumber}", shipment.TrackingNumber);
        return Task.CompletedTask;
    }
}
