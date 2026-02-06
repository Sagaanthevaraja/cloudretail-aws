using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FulfillmentService.Models;
using FulfillmentService.Services;

namespace FulfillmentService.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class ShipmentsController : ControllerBase
{
    private readonly IShipmentService _shipmentService;
    private readonly ILogger<ShipmentsController> _logger;

    public ShipmentsController(IShipmentService shipmentService, ILogger<ShipmentsController> logger)
    {
        _shipmentService = shipmentService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new shipment
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,System")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShipmentResponse>> CreateShipment([FromBody] CreateShipmentRequest request)
    {
        if (request.Items.Count == 0)
        {
            return BadRequest("Shipment must contain at least one item");
        }

        var shipment = await _shipmentService.CreateShipmentAsync(request);
        var response = MapToResponse(shipment);
        
        return CreatedAtAction(nameof(GetShipment), new { id = shipment.Id }, response);
    }

    /// <summary>
    /// Get shipment by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ShipmentResponse>> GetShipment(Guid id)
    {
        var shipment = await _shipmentService.GetShipmentAsync(id);
        
        if (shipment == null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(shipment));
    }

    /// <summary>
    /// Get shipment by order ID
    /// </summary>
    [HttpGet("order/{orderId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ShipmentResponse>> GetShipmentByOrder(Guid orderId)
    {
        var shipment = await _shipmentService.GetShipmentByOrderAsync(orderId);
        
        if (shipment == null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(shipment));
    }

    /// <summary>
    /// Track a shipment by tracking number (public endpoint)
    /// </summary>
    [HttpGet("track/{trackingNumber}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ShipmentResponse>> TrackShipment(string trackingNumber)
    {
        var shipment = await _shipmentService.GetShipmentByTrackingAsync(trackingNumber);
        
        if (shipment == null)
        {
            return NotFound(new { Message = "Tracking number not found" });
        }

        return Ok(MapToResponse(shipment));
    }

    /// <summary>
    /// List shipments with optional status filter
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(List<ShipmentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ShipmentResponse>>> GetShipments(
        [FromQuery] ShipmentStatus? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var shipments = await _shipmentService.GetShipmentsAsync(status, page, pageSize);
        var response = shipments.Select(MapToResponse).ToList();
        
        return Ok(response);
    }

    /// <summary>
    /// Update shipment status
    /// </summary>
    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin,System")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ShipmentResponse>> UpdateStatus(
        Guid id, 
        [FromBody] UpdateShipmentStatusRequest request)
    {
        if (!Enum.TryParse<ShipmentStatus>(request.Status, true, out var status))
        {
            return BadRequest("Invalid shipment status");
        }

        var shipment = await _shipmentService.UpdateShipmentStatusAsync(
            id, 
            status, 
            request.Description ?? status.ToString(),
            request.Location ?? "Unknown");

        if (shipment == null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(shipment));
    }

    /// <summary>
    /// Generate shipping label
    /// </summary>
    [HttpPost("{id:guid}/label")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GenerateLabel(Guid id)
    {
        try
        {
            var labelUrl = await _shipmentService.GenerateShippingLabelAsync(id);
            return Ok(new { LabelUrl = labelUrl });
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Cancel a shipment
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelShipment(Guid id)
    {
        try
        {
            var result = await _shipmentService.CancelShipmentAsync(id);
            
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Webhook endpoint for carrier tracking updates
    /// </summary>
    [HttpPost("webhook")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> TrackingWebhook([FromBody] WebhookPayload payload)
    {
        _logger.LogInformation("Received tracking webhook for {TrackingNumber}", payload.TrackingNumber);
        
        await _shipmentService.ProcessTrackingWebhookAsync(payload);
        
        return Ok();
    }

    private static ShipmentResponse MapToResponse(Shipment shipment)
    {
        return new ShipmentResponse
        {
            Id = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            Carrier = shipment.Carrier,
            Status = shipment.Status.ToString(),
            EstimatedDelivery = shipment.EstimatedDelivery,
            LabelUrl = shipment.LabelUrl,
            ShippingAddress = new ShippingAddressDto
            {
                FullName = shipment.RecipientName,
                AddressLine1 = shipment.AddressLine1,
                AddressLine2 = shipment.AddressLine2,
                City = shipment.City,
                State = shipment.State,
                PostalCode = shipment.PostalCode,
                Country = shipment.Country,
                Phone = shipment.Phone
            },
            TrackingEvents = shipment.TrackingEvents.Select(e => new TrackingEventDto
            {
                Status = e.Status,
                Description = e.Description,
                Location = e.Location,
                Timestamp = e.Timestamp
            }).ToList()
        };
    }
}

public class UpdateShipmentStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
}
