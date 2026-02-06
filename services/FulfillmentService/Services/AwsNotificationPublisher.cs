using System.Text.Json;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Amazon.SQS;
using SqsMessageAttributeValue = Amazon.SQS.Model.MessageAttributeValue;
using SqsSendMessageRequest = Amazon.SQS.Model.SendMessageRequest;
using FulfillmentService.Models;

namespace FulfillmentService.Services;

/// <summary>
/// AWS SNS implementation for publishing fulfillment events (Requirement 5)
/// Publishes events to SNS topics which can trigger AWS Lambda functions (Requirement 7)
/// </summary>
public class AwsSnsNotificationPublisher : INotificationPublisher
{
    private readonly IAmazonSimpleNotificationService _snsClient;
    private readonly string _topicArn;
    private readonly ILogger<AwsSnsNotificationPublisher> _logger;

    public AwsSnsNotificationPublisher(
        IAmazonSimpleNotificationService snsClient,
        IConfiguration configuration,
        ILogger<AwsSnsNotificationPublisher> logger)
    {
        _snsClient = snsClient;
        _topicArn = configuration["AWS:SNS:FulfillmentEventsTopicArn"] ?? "";
        _logger = logger;
    }

    public async Task PublishShipmentCreatedAsync(Shipment shipment)
    {
        await PublishEventAsync("ShipmentCreated", new
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            Carrier = shipment.Carrier,
            EstimatedDelivery = shipment.EstimatedDelivery,
            RecipientName = shipment.RecipientName,
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task PublishShipmentStatusChangedAsync(Shipment shipment, ShipmentStatus previousStatus)
    {
        await PublishEventAsync("ShipmentStatusChanged", new
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            PreviousStatus = previousStatus.ToString(),
            CurrentStatus = shipment.Status.ToString(),
            RecipientName = shipment.RecipientName,
            Timestamp = DateTime.UtcNow
        });

        // Publish delivery notification if delivered
        if (shipment.Status == ShipmentStatus.Delivered)
        {
            await PublishDeliveryNotificationAsync(shipment);
        }
    }

    public async Task PublishDeliveryNotificationAsync(Shipment shipment)
    {
        await PublishEventAsync("PackageDelivered", new
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            RecipientName = shipment.RecipientName,
            DeliveredAt = shipment.DeliveredAt,
            DeliveryAddress = $"{shipment.City}, {shipment.State} {shipment.PostalCode}",
            Timestamp = DateTime.UtcNow
        });
    }

    private async Task PublishEventAsync(string eventType, object data)
    {
        if (string.IsNullOrEmpty(_topicArn))
        {
            _logger.LogDebug("AWS SNS not configured - skipping {EventType} event", eventType);
            return;
        }

        try
        {
            var correlationId = Guid.NewGuid().ToString();
            var request = new PublishRequest
            {
                TopicArn = _topicArn,
                Message = JsonSerializer.Serialize(data),
                MessageAttributes = new Dictionary<string, MessageAttributeValue>
                {
                    ["EventType"] = new MessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = eventType
                    },
                    ["CorrelationId"] = new MessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = correlationId
                    }
                }
            };

            var response = await _snsClient.PublishAsync(request);
            
            _logger.LogInformation(
                "Published {EventType} event to AWS SNS. MessageId: {MessageId}", 
                eventType, response.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish {EventType} event to AWS SNS", eventType);
            throw;
        }
    }
}

/// <summary>
/// AWS SQS implementation for direct queue messaging
/// </summary>
public class AwsSqsNotificationPublisher : INotificationPublisher
{
    private readonly IAmazonSQS _sqsClient;
    private readonly string _queueUrl;
    private readonly ILogger<AwsSqsNotificationPublisher> _logger;

    public AwsSqsNotificationPublisher(
        IAmazonSQS sqsClient,
        IConfiguration configuration,
        ILogger<AwsSqsNotificationPublisher> logger)
    {
        _sqsClient = sqsClient;
        _queueUrl = configuration["AWS:SQS:FulfillmentEventsQueueUrl"] ?? "";
        _logger = logger;
    }

    public async Task PublishShipmentCreatedAsync(Shipment shipment)
    {
        await PublishEventAsync("ShipmentCreated", new
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            Carrier = shipment.Carrier,
            EstimatedDelivery = shipment.EstimatedDelivery,
            RecipientName = shipment.RecipientName,
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task PublishShipmentStatusChangedAsync(Shipment shipment, ShipmentStatus previousStatus)
    {
        await PublishEventAsync("ShipmentStatusChanged", new
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            PreviousStatus = previousStatus.ToString(),
            CurrentStatus = shipment.Status.ToString(),
            RecipientName = shipment.RecipientName,
            Timestamp = DateTime.UtcNow
        });

        if (shipment.Status == ShipmentStatus.Delivered)
        {
            await PublishDeliveryNotificationAsync(shipment);
        }
    }

    public async Task PublishDeliveryNotificationAsync(Shipment shipment)
    {
        await PublishEventAsync("PackageDelivered", new
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            RecipientName = shipment.RecipientName,
            DeliveredAt = shipment.DeliveredAt,
            DeliveryAddress = $"{shipment.City}, {shipment.State} {shipment.PostalCode}",
            Timestamp = DateTime.UtcNow
        });
    }

    private async Task PublishEventAsync(string eventType, object data)
    {
        if (string.IsNullOrEmpty(_queueUrl))
        {
            _logger.LogDebug("AWS SQS not configured - skipping {EventType} event", eventType);
            return;
        }

        try
        {
            var request = new SqsSendMessageRequest
            {
                QueueUrl = _queueUrl,
                MessageBody = JsonSerializer.Serialize(data),
                MessageAttributes = new Dictionary<string, SqsMessageAttributeValue>
                {
                    ["EventType"] = new SqsMessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = eventType
                    }
                }
            };

            var response = await _sqsClient.SendMessageAsync(request);
            
            _logger.LogInformation(
                "Published {EventType} event to AWS SQS. MessageId: {MessageId}", 
                eventType, response.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish {EventType} event to AWS SQS", eventType);
            throw;
        }
    }
}
