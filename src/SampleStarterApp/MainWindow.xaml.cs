using System;
using System.Collections.Generic;

using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace SampleStarterApp;

public sealed partial class MainWindow : Window
{
    // Explicit map instead of Type.GetType, which breaks under trimming.
    private static readonly Dictionary<string, Type> PageMap = new()
    {
        [nameof(Pages.HomePage)] = typeof(Pages.HomePage),
    };

    private static readonly string AppIconPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Images", "SampleStarterAppIcon.ico");

    public MainWindow()
    {
        InitializeComponent();

        // Set custom TitleBar
        this.ExtendsContentIntoTitleBar = true;
        this.SetTitleBar(AppTitleBar);

        // Set custom App Icon
        this.AppWindow.SetIcon(AppIconPath);

        // Customize the TitleBar
        CustomizeTitleBar(TitleBarHeightOption.Tall, TitleBarTheme.UseDefaultAppMode);
    }

    /// <summary>
    /// Customizes the title bar by making it transparent and setting the preferred height and theme.
    /// </summary>
    private void CustomizeTitleBar(TitleBarHeightOption titleBarHeightOption, TitleBarTheme titleBarTheme)
    {
        AppWindowTitleBar titleBar = this.AppWindow.TitleBar;
        titleBar.BackgroundColor = Colors.Transparent;
        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.InactiveBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        titleBar.PreferredHeightOption = titleBarHeightOption;
        titleBar.PreferredTheme = titleBarTheme;
    }

    private void AppNavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.IsSettingsInvoked)
        {
            if (ContentFrame.CurrentSourcePageType != typeof(Pages.SettingsPage))
            {
                ContentFrame.Navigate(typeof(Pages.SettingsPage));
            }
        }
        else if (args.InvokedItemContainer?.Tag is string itemTag &&
            PageMap.TryGetValue(itemTag, out Type? pageType) &&
            ContentFrame.CurrentSourcePageType != pageType)
        {
            ContentFrame.Navigate(pageType);
        }
    }

    private void AppNavigationView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
    {
        if (ContentFrame.CanGoBack)
        {
            ContentFrame.GoBack();
        }
    }

    private void ContentFrame_Loaded(object sender, RoutedEventArgs e)
    {
        if (ContentFrame.SourcePageType is null)
        {
            ContentFrame.Navigate(typeof(Pages.HomePage));
        }
    }

    private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
    {
        AppNavigationView.IsBackEnabled = ContentFrame.CanGoBack;

        if (e.SourcePageType == typeof(Pages.SettingsPage))
        {
            AppNavigationView.SelectedItem = AppNavigationView.SettingsItem;
            return;
        }

        foreach (object item in AppNavigationView.MenuItems)
        {
            if (item is NavigationViewItem navItem &&
                navItem.Tag is string tag &&
                PageMap.TryGetValue(tag, out Type? pageType) &&
                pageType == e.SourcePageType)
            {
                AppNavigationView.SelectedItem = navItem;
                break;
            }
        }
    }

    private void TitleBarSearchBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        // Handle title bar search queries here (e.g., filter items or navigate to a search results page).
    }
}
