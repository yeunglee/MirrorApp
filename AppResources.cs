using System.Globalization;
using System.Resources;

namespace MirrorApp;

public static class AppResources
{
    private static readonly ResourceManager _resourceManager = new(
        "MirrorApp.Resources.Strings.AppResources",
        typeof(AppResources).Assembly);

    public static string GetString(string key)
    {
        var value = _resourceManager.GetString(key, CultureInfo.CurrentUICulture);
        return value ?? key;
    }
}
