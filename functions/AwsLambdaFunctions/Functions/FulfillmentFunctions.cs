using System.Text.Json;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;

namespace AwsLambdaFunctions.Functions;

/// <summary>
/// AWS Lambda functions for Fulfillment processing (Requirement 7)
/// Handles shipment notifications and delivery updates
/// </summary>
public class FulfillmentFunctions
{
    private readonly IAmazonSimpleEmailService _sesClient;

    public FulfillmentFunctions()
    {
        _sesClient = new AmazonSimpleEmailServiceClient();
    }

    /// <summary>
    /// Processes fulfillment events from SQS queue
    /// Triggered when shipments are created or status changes
    /// </summary>
    public async Task<SQSBatchResponse> ProcessFulfillmentEvents(SQSEvent sqsEvent, ILambdaContext context)
    {
        var batchItemFailures = new List<SQSBatchResponse.BatchItemFailure>();

        foreach (var record in sqsEvent.Records)
        {
            try
            {
                context.Logger.LogInformation($"Processing fulfillment message: {record.MessageId}");
                
                var fulfillmentEvent = JsonSerializer.Deserialize<FulfillmentEvent>(record.Body);
                
                if (fulfillmentEvent != null)
                {
                    switch (fulfillmentEvent.EventType)
                    {
                        case "ShipmentCreated":
                            await ProcessShipmentCreatedAsync(fulfillmentEvent, context);
                            break;
                        case "ShipmentStatusChanged":
                            await ProcessShipmentStatusChangedAsync(fulfillmentEvent, context);
                            break;
                        case "PackageDelivered":
                            await ProcessPackageDeliveredAsync(fulfillmentEvent, context);
                            break;
                        default:
                            context.Logger.LogWarning($"Unknown event type: {fulfillmentEvent.EventType}");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                context.Logger.LogError($"Error processing message {record.MessageId}: {ex.Message}");
                batchItemFailures.Add(new SQSBatchResponse.BatchItemFailure
                {
                    ItemIdentifier = record.MessageId
                });
            }
        }

        return new SQSBatchResponse
        {
            BatchItemFailures = batchItemFailures
        };
    }

    private async Task ProcessShipmentCreatedAsync(FulfillmentEvent fulfillmentEvent, ILambdaContext context)
    {
        context.Logger.LogInformation($"Processing shipment created for order: {fulfillmentEvent.OrderId}");
        
        // Send shipment confirmation email
        await SendShipmentEmailAsync(
            fulfillmentEvent.RecipientEmail ?? "",
            "Your order has shipped!",
            $"Your order has been shipped. Tracking number: {fulfillmentEvent.TrackingNumber}",
            context);
    }

    private async Task ProcessShipmentStatusChangedAsync(FulfillmentEvent fulfillmentEvent, ILambdaContext context)
    {
        context.Logger.LogInformation($"Processing shipment status change: {fulfillmentEvent.TrackingNumber}");
        
        // Send status update email
        await SendShipmentEmailAsync(
            fulfillmentEvent.RecipientEmail ?? "",
            "Shipment Status Update",
            $"Your shipment status has changed to: {fulfillmentEvent.CurrentStatus}",
            context);
    }

    private async Task ProcessPackageDeliveredAsync(FulfillmentEvent fulfillmentEvent, ILambdaContext context)
    {
        context.Logger.LogInformation($"Processing package delivered: {fulfillmentEvent.TrackingNumber}");
        
        // Send delivery confirmation email
        await SendShipmentEmailAsync(
            fulfillmentEvent.RecipientEmail ?? "",
            "Your package has been delivered!",
            $"Your package has been delivered at {fulfillmentEvent.DeliveredAt}",
            context);
    }

    private async Task SendShipmentEmailAsync(string toEmail, string subject, string body, ILambdaContext context)
    {
        if (string.IsNullOrEmpty(toEmail))
        {
            context.Logger.LogWarning("No recipient email provided, skipping email send");
            return;
        }

        try
        {
            var request = new SendEmailRequest
            {
                Source = Environment.GetEnvironmentVariable("FROM_EMAIL") ?? "noreply@cloudretail.com",
                Destination = new Destination
                {
                    ToAddresses = new List<string> { toEmail }
                },
                Message = new Message
                {
                    Subject = new Content(subject),
                    Body = new Body
                    {
                        Text = new Content(body)
                    }
                }
            };

            await _sesClient.SendEmailAsync(request);
            context.Logger.LogInformation($"Email sent to {toEmail}");
        }
        catch (Exception ex)
        {
            context.Logger.LogError($"Failed to send email: {ex.Message}");
        }
    }
}

public class FulfillmentEvent
{
    public string EventType { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public Guid ShipmentId { get; set; }
    public string? TrackingNumber { get; set; }
    public string? Carrier { get; set; }
    public string? RecipientName { get; set; }
    public string? RecipientEmail { get; set; }
    public string? CurrentStatus { get; set; }
    public string? PreviousStatus { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime Timestamp { get; set; }
}
