using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FulfillmentService.Models;

public class Shipment
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid OrderId { get; set; }
    
    [Required]
    public string TrackingNumber { get; set; } = string.Empty;
    
    public string Carrier { get; set; } = "FedEx";
    
    public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;
    
    // Shipping Address
    public string RecipientName { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    
    // Package Info
    [Column(TypeName = "decimal(10,2)")]
    public decimal Weight { get; set; }
    
    public string Dimensions { get; set; } = string.Empty; // "L x W x H"
    
    public int PackageCount { get; set; } = 1;
    
    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LabelGeneratedAt { get; set; }
    public DateTime? PickedUpAt { get; set; }
    public DateTime? InTransitAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime EstimatedDelivery { get; set; }
    
    // Tracking Events
    public List<TrackingEvent> TrackingEvents { get; set; } = new();
    
    // Shipping Label
    public string? LabelUrl { get; set; }
}

public class TrackingEvent
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid ShipmentId { get; set; }
    
    public string Status { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public string Location { get; set; } = string.Empty;
    
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public enum ShipmentStatus
{
    Pending,
    LabelGenerated,
    PickedUp,
    InTransit,
    OutForDelivery,
    Delivered,
    Exception,
    Returned
}

public class ShipmentItem
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Weight { get; set; }
}
