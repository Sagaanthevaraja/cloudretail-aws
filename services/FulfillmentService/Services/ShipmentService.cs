using FulfillmentService.Data;
using FulfillmentService.Models;
using Microsoft.EntityFrameworkCore;

namespace FulfillmentService.Services;

public interface IShipmentService
{
    Task<Shipment> CreateShipmentAsync(CreateShipmentRequest request);
    Task<Shipment?> GetShipmentAsync(Guid id);
    Task<Shipment?> GetShipmentByOrderAsync(Guid orderId);
    Task<Shipment?> GetShipmentByTrackingAsync(string trackingNumber);
    Task<List<Shipment>> GetShipmentsAsync(ShipmentStatus? status = null, int page = 1, int pageSize = 20);
    Task<Shipment?> UpdateShipmentStatusAsync(Guid id, ShipmentStatus status, string description, string location);
    Task<bool> CancelShipmentAsync(Guid id);
    Task<string> GenerateShippingLabelAsync(Guid shipmentId);
    Task ProcessTrackingWebhookAsync(WebhookPayload payload);
}

public class ShipmentService : IShipmentService
{
    private readonly FulfillmentDbContext _dbContext;
    private readonly INotificationPublisher _notificationPublisher;
    private readonly ILogger<ShipmentService> _logger;

    public ShipmentService(
        FulfillmentDbContext dbContext,
        INotificationPublisher notificationPublisher,
        ILogger<ShipmentService> logger)
    {
        _dbContext = dbContext;
        _notificationPublisher = notificationPublisher;
        _logger = logger;
    }

    public async Task<Shipment> CreateShipmentAsync(CreateShipmentRequest request)
    {
        var trackingNumber = GenerateTrackingNumber(request.OrderId);
        var estimatedDays = GetEstimatedDeliveryDays(request.ShippingMethod);
        var totalWeight = request.Items.Sum(i => i.Weight * i.Quantity);

        var shipment = new Shipment
        {
            OrderId = request.OrderId,
            TrackingNumber = trackingNumber,
            Carrier = GetCarrierForMethod(request.ShippingMethod),
            Status = ShipmentStatus.Pending,
            RecipientName = request.ShippingAddress.FullName,
            AddressLine1 = request.ShippingAddress.AddressLine1,
            AddressLine2 = request.ShippingAddress.AddressLine2,
            City = request.ShippingAddress.City,
            State = request.ShippingAddress.State,
            PostalCode = request.ShippingAddress.PostalCode,
            Country = request.ShippingAddress.Country,
            Phone = request.ShippingAddress.Phone,
            Weight = totalWeight,
            PackageCount = 1,
            EstimatedDelivery = DateTime.UtcNow.AddDays(estimatedDays),
            TrackingEvents = new List<TrackingEvent>
            {
                new TrackingEvent
                {
                    Status = "Created",
                    Description = "Shipment created, awaiting pickup",
                    Location = "Warehouse",
                    Timestamp = DateTime.UtcNow
                }
            }
        };

        _dbContext.Shipments.Add(shipment);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Created shipment {TrackingNumber} for order {OrderId}", 
            trackingNumber, request.OrderId);

        // Publish shipment created event
        await _notificationPublisher.PublishShipmentCreatedAsync(shipment);

        return shipment;
    }

    public async Task<Shipment?> GetShipmentAsync(Guid id)
    {
        return await _dbContext.Shipments
            .Include(s => s.TrackingEvents.OrderByDescending(t => t.Timestamp))
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Shipment?> GetShipmentByOrderAsync(Guid orderId)
    {
        return await _dbContext.Shipments
            .Include(s => s.TrackingEvents.OrderByDescending(t => t.Timestamp))
            .FirstOrDefaultAsync(s => s.OrderId == orderId);
    }

    public async Task<Shipment?> GetShipmentByTrackingAsync(string trackingNumber)
    {
        return await _dbContext.Shipments
            .Include(s => s.TrackingEvents.OrderByDescending(t => t.Timestamp))
            .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);
    }

    public async Task<List<Shipment>> GetShipmentsAsync(ShipmentStatus? status = null, int page = 1, int pageSize = 20)
    {
        var query = _dbContext.Shipments
            .Include(s => s.TrackingEvents.OrderByDescending(t => t.Timestamp).Take(3))
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(s => s.Status == status.Value);
        }

        return await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Shipment?> UpdateShipmentStatusAsync(Guid id, ShipmentStatus status, string description, string location)
    {
        var shipment = await _dbContext.Shipments
            .Include(s => s.TrackingEvents)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (shipment == null) return null;

        var previousStatus = shipment.Status;
        shipment.Status = status;

        // Update timestamps based on status
        switch (status)
        {
            case ShipmentStatus.LabelGenerated:
                shipment.LabelGeneratedAt = DateTime.UtcNow;
                break;
            case ShipmentStatus.PickedUp:
                shipment.PickedUpAt = DateTime.UtcNow;
                break;
            case ShipmentStatus.InTransit:
                shipment.InTransitAt = DateTime.UtcNow;
                break;
            case ShipmentStatus.Delivered:
                shipment.DeliveredAt = DateTime.UtcNow;
                break;
        }

        // Add tracking event
        shipment.TrackingEvents.Add(new TrackingEvent
        {
            ShipmentId = shipment.Id,
            Status = status.ToString(),
            Description = description,
            Location = location,
            Timestamp = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Updated shipment {TrackingNumber} status from {PreviousStatus} to {Status}", 
            shipment.TrackingNumber, previousStatus, status);

        // Notify about status change
        await _notificationPublisher.PublishShipmentStatusChangedAsync(shipment, previousStatus);

        return shipment;
    }

    public async Task<bool> CancelShipmentAsync(Guid id)
    {
        var shipment = await _dbContext.Shipments.FindAsync(id);
        if (shipment == null) return false;

        // Can only cancel pending or label generated shipments
        if (shipment.Status != ShipmentStatus.Pending && shipment.Status != ShipmentStatus.LabelGenerated)
        {
            throw new InvalidOperationException($"Cannot cancel shipment in {shipment.Status} status");
        }

        _dbContext.Shipments.Remove(shipment);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Cancelled shipment {TrackingNumber}", shipment.TrackingNumber);

        return true;
    }

    public async Task<string> GenerateShippingLabelAsync(Guid shipmentId)
    {
        var shipment = await _dbContext.Shipments.FindAsync(shipmentId);
        if (shipment == null)
        {
            throw new ArgumentException("Shipment not found");
        }

        // In production, this would call a carrier API (FedEx, UPS, etc.) to generate the actual label
        // For now, we generate a mock label URL (stored in AWS S3)
        var labelUrl = $"https://cloudretail-labels.s3.amazonaws.com/labels/{shipment.TrackingNumber}.pdf";
        
        shipment.LabelUrl = labelUrl;
        shipment.Status = ShipmentStatus.LabelGenerated;
        shipment.LabelGeneratedAt = DateTime.UtcNow;
        
        shipment.TrackingEvents.Add(new TrackingEvent
        {
            ShipmentId = shipment.Id,
            Status = "LabelGenerated",
            Description = "Shipping label generated",
            Location = "Warehouse",
            Timestamp = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Generated shipping label for {TrackingNumber}", shipment.TrackingNumber);

        return labelUrl;
    }

    public async Task ProcessTrackingWebhookAsync(WebhookPayload payload)
    {
        var shipment = await GetShipmentByTrackingAsync(payload.TrackingNumber);
        if (shipment == null)
        {
            _logger.LogWarning("Received webhook for unknown tracking number {TrackingNumber}", 
                payload.TrackingNumber);
            return;
        }

        if (Enum.TryParse<ShipmentStatus>(payload.Status, true, out var status))
        {
            await UpdateShipmentStatusAsync(shipment.Id, status, payload.Description, payload.Location);
        }
    }

    private string GenerateTrackingNumber(Guid orderId)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmm");
        var orderPart = orderId.ToString()[..4].ToUpper();
        var random = new Random().Next(1000, 9999);
        return $"CR{timestamp}{orderPart}{random}";
    }

    private int GetEstimatedDeliveryDays(string shippingMethod)
    {
        return shippingMethod.ToLowerInvariant() switch
        {
            "express" => 2,
            "priority" => 3,
            "standard" => 5,
            "economy" => 7,
            _ => 5
        };
    }

    private string GetCarrierForMethod(string shippingMethod)
    {
        return shippingMethod.ToLowerInvariant() switch
        {
            "express" => "FedEx Priority Overnight",
            "priority" => "FedEx 2Day",
            "standard" => "FedEx Ground",
            "economy" => "USPS",
            _ => "FedEx Ground"
        };
    }
}
