using System.Text.Json;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Amazon.SQS;
using SqsMessageAttributeValue = Amazon.SQS.Model.MessageAttributeValue;
using SqsSendMessageRequest = Amazon.SQS.Model.SendMessageRequest;

namespace ShoppingCartService.Services;

/// <summary>
/// AWS SNS/SQS implementation of IEventPublisher for event-driven architecture (Requirement 5)
/// This implementation uses Amazon SNS for pub/sub messaging and can optionally use SQS for queuing
/// </summary>
public class AwsSnsEventPublisher : IEventPublisher
{
    private readonly IAmazonSimpleNotificationService _snsClient;
    private readonly string _topicArn;
    private readonly ILogger<AwsSnsEventPublisher> _logger;

    public AwsSnsEventPublisher(
        IAmazonSimpleNotificationService snsClient,
        IConfiguration configuration,
        ILogger<AwsSnsEventPublisher> logger)
    {
        _snsClient = snsClient;
        _topicArn = configuration["AWS:SNS:CartEventsTopicArn"] ?? "";
        _logger = logger;
    }

    public async Task PublishCartUpdatedEventAsync(string userId, object cartData)
    {
        await PublishEventAsync("CartUpdated", userId, cartData);
    }

    public async Task PublishCartAbandonedEventAsync(string userId, object cartData)
    {
        await PublishEventAsync("CartAbandoned", userId, cartData);
    }

    public async Task PublishCheckoutInitiatedEventAsync(string userId, object cartData)
    {
        await PublishEventAsync("CheckoutInitiated", userId, cartData);
    }

    private async Task PublishEventAsync(string eventType, string userId, object data)
    {
        if (string.IsNullOrEmpty(_topicArn))
        {
            _logger.LogDebug("AWS SNS not configured - skipping {EventType} event", eventType);
            return;
        }

        try
        {
            var eventMessage = new
            {
                EventType = eventType,
                UserId = userId,
                Data = data,
                Timestamp = DateTime.UtcNow,
                CorrelationId = Guid.NewGuid().ToString()
            };

            var request = new PublishRequest
            {
                TopicArn = _topicArn,
                Message = JsonSerializer.Serialize(eventMessage),
                MessageAttributes = new Dictionary<string, MessageAttributeValue>
                {
                    ["EventType"] = new MessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = eventType
                    },
                    ["UserId"] = new MessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = userId
                    },
                    ["CorrelationId"] = new MessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = eventMessage.CorrelationId
                    }
                }
            };

            var response = await _snsClient.PublishAsync(request);
            
            _logger.LogInformation(
                "Published {EventType} event for user {UserId} to SNS. MessageId: {MessageId}", 
                eventType, userId, response.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish {EventType} event for user {UserId} to AWS SNS", eventType, userId);
            throw;
        }
    }
}

/// <summary>
/// AWS SQS implementation for direct queue messaging
/// Use this when you need point-to-point messaging instead of pub/sub
/// </summary>
public class AwsSqsEventPublisher : IEventPublisher
{
    private readonly IAmazonSQS _sqsClient;
    private readonly string _queueUrl;
    private readonly ILogger<AwsSqsEventPublisher> _logger;

    public AwsSqsEventPublisher(
        IAmazonSQS sqsClient,
        IConfiguration configuration,
        ILogger<AwsSqsEventPublisher> logger)
    {
        _sqsClient = sqsClient;
        _queueUrl = configuration["AWS:SQS:CartEventsQueueUrl"] ?? "";
        _logger = logger;
    }

    public async Task PublishCartUpdatedEventAsync(string userId, object cartData)
    {
        await PublishEventAsync("CartUpdated", userId, cartData);
    }

    public async Task PublishCartAbandonedEventAsync(string userId, object cartData)
    {
        await PublishEventAsync("CartAbandoned", userId, cartData);
    }

    public async Task PublishCheckoutInitiatedEventAsync(string userId, object cartData)
    {
        await PublishEventAsync("CheckoutInitiated", userId, cartData);
    }

    private async Task PublishEventAsync(string eventType, string userId, object data)
    {
        if (string.IsNullOrEmpty(_queueUrl))
        {
            _logger.LogDebug("AWS SQS not configured - skipping {EventType} event", eventType);
            return;
        }

        try
        {
            var eventMessage = new
            {
                EventType = eventType,
                UserId = userId,
                Data = data,
                Timestamp = DateTime.UtcNow,
                CorrelationId = Guid.NewGuid().ToString()
            };

            var request = new SqsSendMessageRequest
            {
                QueueUrl = _queueUrl,
                MessageBody = JsonSerializer.Serialize(eventMessage),
                MessageAttributes = new Dictionary<string, SqsMessageAttributeValue>
                {
                    ["EventType"] = new SqsMessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = eventType
                    },
                    ["UserId"] = new SqsMessageAttributeValue
                    {
                        DataType = "String",
                        StringValue = userId
                    }
                }
            };

            var response = await _sqsClient.SendMessageAsync(request);
            
            _logger.LogInformation(
                "Published {EventType} event for user {UserId} to SQS. MessageId: {MessageId}", 
                eventType, userId, response.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish {EventType} event for user {UserId} to AWS SQS", eventType, userId);
            throw;
        }
    }
}
