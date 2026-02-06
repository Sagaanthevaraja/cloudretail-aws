using Polly;
using Polly.CircuitBreaker;

namespace ApiManagement.Middleware;

/// <summary>
/// Circuit Breaker Middleware - Requirement 2
/// Implements circuit breaker pattern for downstream service resilience
/// </summary>
public class CircuitBreakerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CircuitBreakerMiddleware> _logger;
    private readonly AsyncCircuitBreakerPolicy _circuitBreakerPolicy;
    private static readonly Dictionary<string, CircuitBreakerState> _circuitStates = new();

    public CircuitBreakerMiddleware(RequestDelegate next, ILogger<CircuitBreakerMiddleware> logger)
    {
        _next = next;
        _logger = logger;

        // Configure circuit breaker: 5 failures, 30 second break
        _circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TimeoutException>()
            .CircuitBreakerAsync(
                exceptionsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (exception, timespan) =>
                {
                    _logger.LogWarning("Circuit breaker opened for {Duration}s due to {Exception}",
                        timespan.TotalSeconds, exception.Message);
                },
                onReset: () =>
                {
                    _logger.LogInformation("Circuit breaker reset");
                },
                onHalfOpen: () =>
                {
                    _logger.LogInformation("Circuit breaker half-open, testing...");
                });
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        var serviceName = GetServiceName(path);

        try
        {
            // Execute with circuit breaker
            await _circuitBreakerPolicy.ExecuteAsync(async () =>
            {
                await _next(context);

                // Check for downstream errors
                if (context.Response.StatusCode >= 500)
                {
                    throw new HttpRequestException($"Downstream service returned {context.Response.StatusCode}");
                }
            });
        }
        catch (BrokenCircuitException)
        {
            _logger.LogWarning("Circuit breaker is open for service: {Service}", serviceName);
            
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.ContentType = "application/json";
            
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Service Temporarily Unavailable",
                message = "The service is experiencing issues. Please try again later.",
                service = serviceName,
                circuitState = "Open"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in circuit breaker middleware");
            throw;
        }
    }

    private static string GetServiceName(string path)
    {
        if (path.Contains("/api/catalog")) return "CatalogService";
        if (path.Contains("/api/cart")) return "ShoppingCartService";
        if (path.Contains("/api/orders") || path.Contains("/api/transactions")) return "TransactionService";
        if (path.Contains("/api/auth") || path.Contains("/api/users")) return "IdentityService";
        if (path.Contains("/api/fulfillment")) return "FulfillmentService";
        return "Unknown";
    }
}

public class CircuitBreakerState
{
    public string ServiceName { get; set; } = "";
    public string State { get; set; } = "Closed";
    public int FailureCount { get; set; }
    public DateTime? LastFailure { get; set; }
    public DateTime? OpenedAt { get; set; }
}
