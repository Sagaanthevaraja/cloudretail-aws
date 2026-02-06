using Amazon;
using Amazon.Runtime;
using Amazon.SimpleNotificationService;
using Amazon.SQS;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ShoppingCartService.Aws;

/// <summary>
/// AWS Configuration Extension for ShoppingCartService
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
        var awsOptions = configuration.GetSection("AWS");
        var region = awsOptions["Region"] ?? "us-east-1";
        var useLocalStack = awsOptions.GetValue<bool>("UseLocalStack", false);
        var regionEndpoint = RegionEndpoint.GetBySystemName(region);

        if (useLocalStack)
        {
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
