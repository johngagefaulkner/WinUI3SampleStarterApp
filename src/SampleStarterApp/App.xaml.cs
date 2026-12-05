using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

namespace SampleStarterApp;

public partial class App : Application
{
    /// <summary>
    /// Gets the <see cref="MainWindow"/> for the application.
    /// </summary>
    public static MainWindow AppMainWindow { get; private set; } = null!;

    public App() => InitializeComponent();

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    /// <param name="args">Details about the launch request and process.</param>
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        AppMainWindow = new();
        ApplyAppTheme(ThemeSettings.Load());
        AppMainWindow.Activate();
    }

    /// <summary>
    /// Gets the <see cref="ElementTheme"/> that's actually applied to the Content of the <see cref="MainWindow"/>.
    /// </summary>
    /// <remarks>Note: This returns the actual theme applied, which may differ from the requested theme.</remarks>
    /// <returns><see cref="ElementTheme"/> representing the actual theme applied to the content.</returns>
    public static ElementTheme GetAppTheme()
    {
        if (AppMainWindow.Content is FrameworkElement fwElement)
        {
            return fwElement.ActualTheme;
        }

        return ElementTheme.Default;
    }

    /// <summary>
    /// Applies and persists the visual theme for the app's main content and the TitleBar.
    /// </summary>
    /// <remarks>If the content is a <see cref="FrameworkElement"/>, its <see cref="FrameworkElement.RequestedTheme"/> property is updated. The app
    /// window's <see cref="AppWindowTitleBar.PreferredTheme"/> is also set to match the specified theme.</remarks>
    /// <param name="theme">The app theme to apply to the content and <see cref="AppWindowTitleBar"/>. Must be a valid value of the <see cref="ElementTheme"/> enumeration.</param>
    public static void SetAppTheme(ElementTheme theme)
    {
        ApplyAppTheme(theme);
        ThemeSettings.Save(theme);
    }

    private static void ApplyAppTheme(ElementTheme theme)
    {
        AppMainWindow.AppWindow.TitleBar.PreferredTheme = theme switch
        {
            ElementTheme.Default => TitleBarTheme.UseDefaultAppMode,
            ElementTheme.Light => TitleBarTheme.Light,
            ElementTheme.Dark => TitleBarTheme.Dark,
            _ => TitleBarTheme.UseDefaultAppMode
        };

        if (AppMainWindow.Content is FrameworkElement fwElement)
        {
            fwElement.RequestedTheme = theme;
        }
    }
}
