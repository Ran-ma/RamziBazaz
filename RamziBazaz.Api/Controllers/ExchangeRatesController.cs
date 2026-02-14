using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ExchangeRatesController : ControllerBase
{
    private readonly ExchangeRateApiService _fx;
    private readonly IConfiguration _cfg;

    public ExchangeRatesController(ExchangeRateApiService fx, IConfiguration cfg)
    {
        _fx = fx;
        _cfg = cfg;
    }

    [HttpGet("latest")]
    public async Task<IActionResult> Latest([FromQuery] string? @base = null)
    {
        var baseCurrency = (@base ?? _cfg["CurrencyApi:BaseCurrency"] ?? "USD").ToUpperInvariant();
        var rates = await _fx.GetLatestAsync(baseCurrency);
        return Ok(new { Base = baseCurrency, Rates = rates });
    }

    [HttpGet("convert")]
    public async Task<IActionResult> Convert(
        [FromQuery] decimal amount,
        [FromQuery] string from,
        [FromQuery] string to,
        [FromQuery] string? @base = null)
    {
        var baseCurrency = (@base ?? _cfg["CurrencyApi:BaseCurrency"] ?? "USD").ToUpperInvariant();
        var rates = await _fx.GetLatestAsync(baseCurrency);

        var result = ExchangeRateApiService.Convert(amount, from, to, rates, baseCurrency);
        return Ok(new { amount, from = from.ToUpperInvariant(), to = to.ToUpperInvariant(), baseCurrency, result });
    }
}
