using Amazon;
using Amazon.Runtime;
using Amazon.SimpleNotificationService;
using Amazon.SQS;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CloudRetail.Aws;

/// <summary>
/// AWS Configuration Extension for .NET services
/// Provides easy setup for AWS SDK services including SNS and SQS
/// </summary>
public static class AwsServiceExtensions
{
    /// <summary>
    /// Adds AWS SDK services to the dependency injection container
    /// Configure AWS credentials using appsettings.json, environment variables, or IAM roles
    /// </summary>
    public static IServiceCollection AddAwsServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Get AWS configuration
        var awsOptions = configuration.GetSection("AWS");
        var region = awsOptions["Region"] ?? "us-east-1";
        var useLocalStack = awsOptions.GetValue<bool>("UseLocalStack", false);

        // Configure AWS region
        var regionEndpoint = RegionEndpoint.GetBySystemName(region);

        if (useLocalStack)
        {
            // For local development with LocalStack
            var localStackEndpoint = awsOptions["LocalStackEndpoint"] ?? "http://localhost:4566";
            
            services.AddSingleton<IAmazonSimpleNotificationService>(sp =>
            {
                var config = new AmazonSimpleNotificationServiceConfig
                {
                    ServiceURL = localStackEndpoint,
                    UseHttp = true
                };
                return new AmazonSimpleNotificationServiceClient(
                    new BasicAWSCredentials("test", "test"), config);
            });

            services.AddSingleton<IAmazonSQS>(sp =>
            {
                var config = new AmazonSQSConfig
                {
                    ServiceURL = localStackEndpoint,
                    UseHttp = true
                };
                return new AmazonSQSClient(
                    new BasicAWSCredentials("test", "test"), config);
            });
        }
        else
        {
            // For production AWS
            // Uses default credential chain: Environment variables, shared credentials file, or IAM role
            services.AddSingleton<IAmazonSimpleNotificationService>(sp =>
            {
                return new AmazonSimpleNotificationServiceClient(regionEndpoint);
            });

            services.AddSingleton<IAmazonSQS>(sp =>
            {
                return new AmazonSQSClient(regionEndpoint);
            });
        }

        return services;
    }
}

/// <summary>
/// AWS Configuration options for appsettings.json
/// </summary>
public class AwsOptions
{
    public string Region { get; set; } = "us-east-1";
    public bool UseLocalStack { get; set; } = false;
    public string? LocalStackEndpoint { get; set; }
    public AwsSnsOptions SNS { get; set; } = new();
    public AwsSqsOptions SQS { get; set; } = new();
    public AwsS3Options S3 { get; set; } = new();
}

public class AwsSnsOptions
{
    public string? OrderEventsTopicArn { get; set; }
    public string? CartEventsTopicArn { get; set; }
    public string? FulfillmentEventsTopicArn { get; set; }
}

public class AwsSqsOptions
{
    public string? OrderEventsQueueUrl { get; set; }
    public string? CartEventsQueueUrl { get; set; }
    public string? FulfillmentEventsQueueUrl { get; set; }
}

public class AwsS3Options
{
    public string? BucketName { get; set; }
    public string? Region { get; set; }
}
