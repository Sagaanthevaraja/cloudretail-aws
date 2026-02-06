using FulfillmentService.Models;

namespace FulfillmentService.Services;

/// <summary>
/// Calculates shipping rates based on destination and package details
/// In production, this would integrate with carrier APIs
/// </summary>
public interface IShippingRateService
{
    Task<List<ShippingRate>> GetRatesAsync(ShippingRateRequest request);
    Task<decimal> GetRateAsync(string carrier, string serviceLevel, ShippingRateRequest request);
}

public class ShippingRateService : IShippingRateService
{
    private readonly ILogger<ShippingRateService> _logger;

    // Base rates per pound for different service levels
    private static readonly Dictionary<string, decimal> BaseRates = new()
    {
        { "FedEx_Priority_Overnight", 25.99m },
        { "FedEx_2Day", 15.99m },
        { "FedEx_Ground", 9.99m },
        { "UPS_NextDay", 27.99m },
        { "UPS_2Day", 16.99m },
        { "UPS_Ground", 10.99m },
        { "USPS_Priority", 8.99m },
        { "USPS_Ground", 5.99m }
    };

    public ShippingRateService(ILogger<ShippingRateService> logger)
    {
        _logger = logger;
    }

    public Task<List<ShippingRate>> GetRatesAsync(ShippingRateRequest request)
    {
        var totalWeight = request.Packages.Sum(p => p.Weight);
        var rates = new List<ShippingRate>();

        // Add FedEx rates
        rates.Add(CalculateRate("FedEx", "Priority Overnight", totalWeight, 1, request.ToAddress));
        rates.Add(CalculateRate("FedEx", "2Day", totalWeight, 2, request.ToAddress));
        rates.Add(CalculateRate("FedEx", "Ground", totalWeight, 5, request.ToAddress));

        // Add UPS rates
        rates.Add(CalculateRate("UPS", "Next Day Air", totalWeight, 1, request.ToAddress));
        rates.Add(CalculateRate("UPS", "2nd Day Air", totalWeight, 2, request.ToAddress));
        rates.Add(CalculateRate("UPS", "Ground", totalWeight, 5, request.ToAddress));

        // Add USPS rates
        rates.Add(CalculateRate("USPS", "Priority Mail", totalWeight, 3, request.ToAddress));
        rates.Add(CalculateRate("USPS", "Ground Advantage", totalWeight, 7, request.ToAddress));

        _logger.LogInformation("Calculated {Count} shipping rates for {Weight} lbs to {City}, {State}", 
            rates.Count, totalWeight, request.ToAddress.City, request.ToAddress.State);

        return Task.FromResult(rates.OrderBy(r => r.Price).ToList());
    }

    public Task<decimal> GetRateAsync(string carrier, string serviceLevel, ShippingRateRequest request)
    {
        var totalWeight = request.Packages.Sum(p => p.Weight);
        var rate = CalculateRate(carrier, serviceLevel, totalWeight, 5, request.ToAddress);
        return Task.FromResult(rate.Price);
    }

    private ShippingRate CalculateRate(string carrier, string serviceLevel, decimal weight, int estimatedDays, ShippingAddressDto destination)
    {
        var key = $"{carrier}_{serviceLevel.Replace(" ", "_")}";
        
        // Get base rate or use default
        var baseRate = BaseRates.TryGetValue(key, out var rate) ? rate : 12.99m;
        
        // Calculate weight-based price
        var weightCharge = Math.Ceiling(weight) * (baseRate * 0.1m);
        
        // Add zone surcharge based on state
        var zoneSurcharge = GetZoneSurcharge(destination.State);
        
        // Calculate final price
        var price = Math.Round(baseRate + weightCharge + zoneSurcharge, 2);
        
        // Apply free shipping threshold
        if (price > 0 && weight <= 5 && estimatedDays >= 5)
        {
            price = Math.Max(price, 0); // Could apply discounts here
        }

        return new ShippingRate
        {
            Carrier = carrier,
            ServiceLevel = serviceLevel,
            Price = price,
            EstimatedDays = estimatedDays + GetZoneDelay(destination.State)
        };
    }

    private decimal GetZoneSurcharge(string state)
    {
        // Remote states have higher surcharges
        return state.ToUpperInvariant() switch
        {
            "AK" => 15.00m,
            "HI" => 18.00m,
            "PR" => 12.00m,
            _ => 0m
        };
    }

    private int GetZoneDelay(string state)
    {
        return state.ToUpperInvariant() switch
        {
            "AK" => 2,
            "HI" => 3,
            "PR" => 2,
            _ => 0
        };
    }
}
