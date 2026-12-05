using System;

using Microsoft.UI.Xaml;
using Windows.Storage;

namespace SampleStarterApp;

/// <summary>
/// Persists the user's theme choice in packaged <see cref="ApplicationData.LocalSettings"/>.
/// </summary>
internal static class ThemeSettings
{
    private const string ThemeKey = "AppTheme";

    public static ElementTheme Load()
    {
        if (ApplicationData.Current.LocalSettings.Values.TryGetValue(ThemeKey, out object? rawValue) &&
            rawValue is string themeName &&
            Enum.TryParse(themeName, out ElementTheme theme) &&
            Enum.IsDefined(theme))
        {
            return theme;
        }

        return ElementTheme.Default;
    }

    public static void Save(ElementTheme theme)
    {
        ApplicationData.Current.LocalSettings.Values[ThemeKey] = theme.ToString();
    }
}
