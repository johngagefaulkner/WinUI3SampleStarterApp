using System;

using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

namespace SampleStarterApp;

public sealed partial class MainWindow : Window
{
    private static readonly string AppIconPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Images", "SampleStarterAppIcon.ico");

    public MainWindow()
    {
        InitializeComponent();

        // Set custom TitleBar
        this.ExtendsContentIntoTitleBar = true;
        this.SetTitleBar(AppTitleBar);

        // Set custom App Icon
        this.AppWindow.SetIcon(AppIconPath);
        this.AppWindow.SetTaskbarIcon(AppIconPath);
        this.AppWindow.SetTitleBarIcon(AppIconPath);

        // Customize the TitleBar
        CustomizeTitleBar(TitleBarHeightOption.Tall, TitleBarTheme.UseDefaultAppMode);
    }

    /// <summary>
    /// Customizes the title bar by making it transparent and setting the preferred height and theme.
    /// </summary>
    private void CustomizeTitleBar(TitleBarHeightOption titleBarHeightOption, TitleBarTheme titleBarTheme)
    {
        AppWindowTitleBar _titleBar = this.AppWindow.TitleBar;
        _titleBar.BackgroundColor = Colors.Transparent;
        _titleBar.ButtonBackgroundColor = Colors.Transparent;
        _titleBar.InactiveBackgroundColor = Colors.Transparent;
        _titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        _titleBar.PreferredHeightOption = titleBarHeightOption;
        _titleBar.PreferredTheme = titleBarTheme;

        if (_titleBar.PreferredHeightOption is TitleBarHeightOption.Tall)
        {
            // Adjust the TitleBar height to accommodate the default Tall height option, 48px.
            double titleBarHeight = 48;
            AppTitleBar.Height = titleBarHeight;
            AppTitleBar.MinHeight = titleBarHeight;
            AppTitleBar.MaxHeight = titleBarHeight;
        }
    }

    private void AppContentFrame_Loaded(object sender, RoutedEventArgs e)
    {
        if (AppContentFrame.SourcePageType == null)
        {
            AppContentFrame.Navigate(typeof(MainPage));
        }
    }
}
