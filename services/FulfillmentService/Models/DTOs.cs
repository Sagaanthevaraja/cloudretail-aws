namespace FulfillmentService.Models;

public class CreateShipmentRequest
{
    public Guid OrderId { get; set; }
    public ShippingAddressDto ShippingAddress { get; set; } = new();
    public List<ShipmentItemDto> Items { get; set; } = new();
    public string ShippingMethod { get; set; } = "Standard";
}

public class ShippingAddressDto
{
    public string FullName { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "US";
    public string Phone { get; set; } = string.Empty;
}

public class ShipmentItemDto
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Weight { get; set; }
}

public class ShipmentResponse
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public string Carrier { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime EstimatedDelivery { get; set; }
    public string? LabelUrl { get; set; }
    public ShippingAddressDto ShippingAddress { get; set; } = new();
    public List<TrackingEventDto> TrackingEvents { get; set; } = new();
}

public class TrackingEventDto
{
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class TrackingRequest
{
    public string TrackingNumber { get; set; } = string.Empty;
}

public class WebhookPayload
{
    public string EventType { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class ShippingRateRequest
{
    public ShippingAddressDto FromAddress { get; set; } = new();
    public ShippingAddressDto ToAddress { get; set; } = new();
    public List<PackageDto> Packages { get; set; } = new();
}

public class PackageDto
{
    public decimal Weight { get; set; }
    public decimal Length { get; set; }
    public decimal Width { get; set; }
    public decimal Height { get; set; }
}

public class ShippingRate
{
    public string Carrier { get; set; } = string.Empty;
    public string ServiceLevel { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int EstimatedDays { get; set; }
}
