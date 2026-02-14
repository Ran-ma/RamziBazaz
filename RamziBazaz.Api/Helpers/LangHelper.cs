using System.Globalization;

namespace RamziBazaz.Api.Helpers;

public static class LangHelper
{
    public static string Lang() => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    public static string Pick(string? en, string? ar, string? ku)
    {
        var lang = Lang();
        return lang switch
        {
            "ar" => ar ?? en ?? ku ?? "",
            "ku" => ku ?? en ?? ar ?? "",
            _ => en ?? ar ?? ku ?? ""
        };
    }

    public static DateTime? ToUtc(DateTime? dt)
    {
        if (dt == null) return null;

        // datetime-local comes as Unspecified → treat it as local then convert
        if (dt.Value.Kind == DateTimeKind.Unspecified)
            return DateTime.SpecifyKind(dt.Value, DateTimeKind.Local).ToUniversalTime();

        if (dt.Value.Kind == DateTimeKind.Local)
            return dt.Value.ToUniversalTime();

        return dt; // already UTC
    }

}
