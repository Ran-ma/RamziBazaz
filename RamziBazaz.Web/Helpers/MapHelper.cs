namespace RamziBazaz.Web.Helpers;

public static class MapHelper
{
    public static string Decide(string citySlug)
    {
        citySlug = (citySlug ?? "").ToLowerInvariant();
        // Expand later (or use CountryCode in DB)
        return citySlug is "guangzhou" or "shanghai" or "beijing" or "shenzhen"
            ? "baidu"
            : "google";
    }
}
