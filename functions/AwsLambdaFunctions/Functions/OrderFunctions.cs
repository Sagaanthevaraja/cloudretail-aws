using System.Text.Json;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace AwsLambdaFunctions.Functions;

/// <summary>
/// AWS Lambda functions for Order processing (Requirement 7)
/// Equivalent to Azure Functions but using AWS Lambda with SQS triggers
/// </summary>
public class OrderFunctions
{
    public OrderFunctions()
    {
    }

    /// <summary>
    /// Processes order events from SQS queue
    /// Triggered when orders are created, completed, or failed
    /// </summary>
    public async Task<SQSBatchResponse> ProcessOrderEvents(SQSEvent sqsEvent, ILambdaContext context)
    {
        var batchItemFailures = new List<SQSBatchResponse.BatchItemFailure>();

        foreach (var record in sqsEvent.Records)
        {
            try
            {
                context.Logger.LogInformation($"Processing message: {record.MessageId}");
                
                var orderEvent = JsonSerializer.Deserialize<OrderEvent>(record.Body);
                
                if (orderEvent != null)
                {
                    switch (orderEvent.EventType)
                    {
                        case "OrderCompleted":
                            await ProcessOrderCompletedAsync(orderEvent, context);
                            break;
                        case "OrderFailed":
                            await ProcessOrderFailedAsync(orderEvent, context);
                            break;
                        case "OrderStatusChanged":
                            await ProcessOrderStatusChangedAsync(orderEvent, context);
                            break;
                        default:
                            context.Logger.LogWarning($"Unknown event type: {orderEvent.EventType}");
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

    /// <summary>
    /// Scheduled function to generate daily order reports
    /// Triggered by EventBridge scheduled rule
    /// </summary>
    public async Task GenerateDailyOrderReport(object input, ILambdaContext context)
    {
        context.Logger.LogInformation("Generating daily order report...");
        
        // Simulate report generation
        var reportDate = DateTime.UtcNow.Date.AddDays(-1);
        
        var report = new
        {
            ReportDate = reportDate,
            GeneratedAt = DateTime.UtcNow,
            Summary = new
            {
                TotalOrders = 0,
                TotalRevenue = 0m,
                AverageOrderValue = 0m
            }
        };
        
        context.Logger.LogInformation($"Report generated for {reportDate:yyyy-MM-dd}");
        
        // In production, save to S3 or send via SES
        await Task.CompletedTask;
    }

    private async Task ProcessOrderCompletedAsync(OrderEvent orderEvent, ILambdaContext context)
    {
        context.Logger.LogInformation($"Processing completed order: {orderEvent.OrderId}");
        
        // Send confirmation email via SES
        // Update analytics
        // Trigger fulfillment
        
        await Task.CompletedTask;
    }

    private async Task ProcessOrderFailedAsync(OrderEvent orderEvent, ILambdaContext context)
    {
        context.Logger.LogInformation($"Processing failed order: {orderEvent.OrderId}");
        
        // Send failure notification
        // Log for investigation
        // Update metrics
        
        await Task.CompletedTask;
    }

    private async Task ProcessOrderStatusChangedAsync(OrderEvent orderEvent, ILambdaContext context)
    {
        context.Logger.LogInformation($"Order status changed: {orderEvent.OrderId}");
        
        // Update customer notifications
        // Update dashboards
        
        await Task.CompletedTask;
    }
}

public class OrderEvent
{
    public string EventType { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public string? UserId { get; set; }
    public string? OrderNumber { get; set; }
    public decimal? Total { get; set; }
    public string? Status { get; set; }
    public DateTime Timestamp { get; set; }
    public string? CorrelationId { get; set; }
}
