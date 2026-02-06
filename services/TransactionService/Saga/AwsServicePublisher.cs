using System.Text.Json;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Amazon.SQS;
using SqsMessageAttributeValue = Amazon.SQS.Model.MessageAttributeValue;
using SqsSendMessageRequest = Amazon.SQS.Model.SendMessageRequest;
using TransactionService.Models;

namespace TransactionService.Saga;

/// <summary>
/// AWS SNS implementation of IServiceBusPublisher for event-driven architecture (Requirement 5)
/// Publishes order events to SNS topics which can trigger AWS Lambda functions (Requirement 7)
/// </summary>
public class AwsSnsPublisher : IServiceBusPublisher
{
    private readonly IAmazonSimpleNotificationService _snsClient;
    private readonly string _topicArn;
    private readonly ILogger<AwsSnsPublisher> _logger;

    public AwsSnsPublisher(
        IAmazonSimpleNotificationService snsClient,
        IConfiguration configuration,
        ILogger<AwsSnsPublisher> logger)
    {
        _snsClient = snsClient;
        _topicArn = configuration["AWS:SNS:OrderEventsTopicArn"] ?? "";
        _logger = logger;
    }

    public async Task PublishOrderCompletedEventAsync(Order order)
    {
        await PublishEventAsync("OrderCompleted", order);
    }

    public async Task PublishOrderFailedEventAsync(Order order)
    {
        await PublishEventAsync("OrderFailed", order);
    }

    public async Task PublishOrderStatusChangedEventAsync(Order order, OrderStatus previousStatus)
    {
        await PublishEventAsync("OrderStatusChanged", new 
        { 
            Order = order, 
            PreviousStatus = previousStatus.ToString() 
        });
    }

    private async Task PublishEventAsync(string eventType, object data)
    {
        if (string.IsNullOrEmpty(_topicArn))
        {
            _logger.LogDebug("AWS SNS not configured - skipping event {EventType}", eventType);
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
        }
    }
}

/// <summary>
/// AWS SQS implementation of IServiceBusPublisher for direct queue messaging
/// </summary>
public class AwsSqsPublisher : IServiceBusPublisher
{
    private readonly IAmazonSQS _sqsClient;
    private readonly string _queueUrl;
    private readonly ILogger<AwsSqsPublisher> _logger;

    public AwsSqsPublisher(
        IAmazonSQS sqsClient,
        IConfiguration configuration,
        ILogger<AwsSqsPublisher> logger)
    {
        _sqsClient = sqsClient;
        _queueUrl = configuration["AWS:SQS:OrderEventsQueueUrl"] ?? "";
        _logger = logger;
    }

    public async Task PublishOrderCompletedEventAsync(Order order)
    {
        await PublishEventAsync("OrderCompleted", order);
    }

    public async Task PublishOrderFailedEventAsync(Order order)
    {
        await PublishEventAsync("OrderFailed", order);
    }

    public async Task PublishOrderStatusChangedEventAsync(Order order, OrderStatus previousStatus)
    {
        await PublishEventAsync("OrderStatusChanged", new 
        { 
            Order = order, 
            PreviousStatus = previousStatus.ToString() 
        });
    }

    private async Task PublishEventAsync(string eventType, object data)
    {
        if (string.IsNullOrEmpty(_queueUrl))
        {
            _logger.LogDebug("AWS SQS not configured - skipping event {EventType}", eventType);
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
        }
    }
}

/// <summary>
/// Null implementation for when no message bus is configured (local development)
/// </summary>
public class NullServiceBusPublisher : IServiceBusPublisher
{
    private readonly ILogger<NullServiceBusPublisher> _logger;

    public NullServiceBusPublisher(ILogger<NullServiceBusPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishOrderCompletedEventAsync(Order order)
    {
        _logger.LogDebug("NullServiceBusPublisher: OrderCompleted for {OrderId}", order.Id);
        return Task.CompletedTask;
    }

    public Task PublishOrderFailedEventAsync(Order order)
    {
        _logger.LogDebug("NullServiceBusPublisher: OrderFailed for {OrderId}", order.Id);
        return Task.CompletedTask;
    }

    public Task PublishOrderStatusChangedEventAsync(Order order, OrderStatus previousStatus)
    {
        _logger.LogDebug("NullServiceBusPublisher: OrderStatusChanged for {OrderId}", order.Id);
        return Task.CompletedTask;
    }
}
