using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FulfillmentService.Models;
using FulfillmentService.Services;

namespace FulfillmentService.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/shipping")]
[ApiVersion("1.0")]
public class ShippingRatesController : ControllerBase
{
    private readonly IShippingRateService _rateService;

    public ShippingRatesController(IShippingRateService rateService)
    {
        _rateService = rateService;
    }

    /// <summary>
    /// Get available shipping rates
    /// </summary>
    [HttpPost("rates")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ShippingRate>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ShippingRate>>> GetRates([FromBody] ShippingRateRequest request)
    {
        var rates = await _rateService.GetRatesAsync(request);
        return Ok(rates);
    }

    /// <summary>
    /// Get a specific shipping rate
    /// </summary>
    [HttpPost("rates/{carrier}/{serviceLevel}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
    public async Task<ActionResult<decimal>> GetRate(
        string carrier, 
        string serviceLevel,
        [FromBody] ShippingRateRequest request)
    {
        var rate = await _rateService.GetRateAsync(carrier, serviceLevel, request);
        return Ok(new { Rate = rate });
    }
}
