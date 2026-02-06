using System.Text.Json;

namespace ShoppingCartService.Services;

public interface IEventPublisher
{
    Task PublishCartUpdatedEventAsync(string userId, object cartData);
    Task PublishCartAbandonedEventAsync(string userId, object cartData);
    Task PublishCheckoutInitiatedEventAsync(string userId, object cartData);
}

// Fallback publisher when AWS SNS is not configured
public class NullEventPublisher : IEventPublisher
{
    private readonly ILogger<NullEventPublisher> _logger;

    public NullEventPublisher(ILogger<NullEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishCartUpdatedEventAsync(string userId, object cartData)
    {
        _logger.LogDebug("NullEventPublisher: CartUpdated for {UserId}", userId);
        return Task.CompletedTask;
    }

    public Task PublishCartAbandonedEventAsync(string userId, object cartData)
    {
        _logger.LogDebug("NullEventPublisher: CartAbandoned for {UserId}", userId);
        return Task.CompletedTask;
    }

    public Task PublishCheckoutInitiatedEventAsync(string userId, object cartData)
    {
        _logger.LogDebug("NullEventPublisher: CheckoutInitiated for {UserId}", userId);
        return Task.CompletedTask;
    }
}
