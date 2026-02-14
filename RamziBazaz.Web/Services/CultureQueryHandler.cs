using System.Globalization;

namespace RamziBazaz.Web.Services;

public class CultureQueryHandler : DelegatingHandler
{
    private static readonly HashSet<string> Supported = new(StringComparer.OrdinalIgnoreCase)
    {
        "en", "ar", "ku", "ckb" // keep ckb if you use it
    };

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; // ✅ en/ar/ku
        if (!Supported.Contains(culture))
            culture = "ar";

        if (request.RequestUri != null)
        {
            var uri = request.RequestUri.ToString();

            if (!uri.Contains("culture=", StringComparison.OrdinalIgnoreCase))
            {
                uri += uri.Contains('?') ? $"&culture={culture}" : $"?culture={culture}";
                request.RequestUri = new Uri(uri);
            }
        }

        return base.SendAsync(request, cancellationToken);
    }
}
