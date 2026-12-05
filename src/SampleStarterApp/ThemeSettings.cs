using System;
using System.IO;

using Microsoft.UI.Xaml;

namespace SampleStarterApp;

/// <summary>
/// Persists the user's theme choice to a file so it works for both packaged and unpackaged launches.
/// </summary>
internal static class ThemeSettings
{
    private static readonly string SettingsFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SampleStarterApp",
        "theme.txt");

    public static ElementTheme Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath) &&
                Enum.TryParse(File.ReadAllText(SettingsFilePath).Trim(), out ElementTheme theme) &&
                Enum.IsDefined(theme))
            {
                return theme;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }

        return ElementTheme.Default;
    }

    public static void Save(ElementTheme theme)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFilePath)!);
            File.WriteAllText(SettingsFilePath, theme.ToString());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
