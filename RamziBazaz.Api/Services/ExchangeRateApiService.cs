using System.Net.Http.Json;

public class ExchangeRateApiResponse
{
    public string Result { get; set; } = "";
    public string Base_Code { get; set; } = "USD";
    public Dictionary<string, decimal> Conversion_Rates { get; set; } = new();
    public string? Error_Type { get; set; }
}

public class ExchangeRateApiService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _cfg;

    public ExchangeRateApiService(IHttpClientFactory factory, IConfiguration cfg)
    {
        _http = factory.CreateClient("ExchangeRateApi");
        _cfg = cfg;
    }

    public async Task<Dictionary<string, decimal>> GetLatestAsync(string? baseCurrency = null)
    {
        baseCurrency = (baseCurrency ?? _cfg["CurrencyApi:BaseCurrency"] ?? "USD").ToUpperInvariant();
        var key = _cfg["CurrencyApi:ApiKey"];

        if (string.IsNullOrWhiteSpace(key))
            throw new Exception("CurrencyApi:ApiKey is missing in appsettings.json");

        // ExchangeRate-API standard/latest endpoint pattern:
        // https://v6.exchangerate-api.com/v6/{API_KEY}/latest/USD
        var url = $"{key}/latest/{baseCurrency}";
        var resp = await _http.GetFromJsonAsync<ExchangeRateApiResponse>(url);

        if (resp == null)
            throw new Exception("Currency provider returned empty response.");

        if (!string.Equals(resp.Result, "success", StringComparison.OrdinalIgnoreCase))
            throw new Exception($"Currency provider error: {resp.Error_Type ?? resp.Result}");

        // This dictionary should include IQD, CNY, AED, etc. (if supported).
        return resp.Conversion_Rates
            .ToDictionary(k => k.Key.ToUpperInvariant(), v => v.Value);
    }

    public static decimal Convert(decimal amount, string from, string to, Dictionary<string, decimal> rates, string baseCurrency)
    {
        from = from.ToUpperInvariant();
        to = to.ToUpperInvariant();
        baseCurrency = baseCurrency.ToUpperInvariant();

        // rates: base -> X
        decimal ToBase(decimal v, string cur)
        {
            if (cur == baseCurrency) return v;
            if (!rates.TryGetValue(cur, out var r) || r == 0) throw new Exception($"Missing rate for {cur}");
            return v / r;
        }

        decimal FromBase(decimal v, string cur)
        {
            if (cur == baseCurrency) return v;
            if (!rates.TryGetValue(cur, out var r)) throw new Exception($"Missing rate for {cur}");
            return v * r;
        }

        return FromBase(ToBase(amount, from), to);
    }
}
