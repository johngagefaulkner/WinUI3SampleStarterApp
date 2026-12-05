using System;
using System.Collections.Generic;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SampleStarterApp;

public sealed partial class MainPage : Page
{
    private static readonly Dictionary<string, Type> PageMap = new()
    {
        [nameof(Pages.HomePage)] = typeof(Pages.HomePage),
    };

    public MainPage()
    {
        InitializeComponent();
    }

    private void AppNavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.IsSettingsInvoked)
        {
            ContentFrame.Navigate(typeof(Pages.SettingsPage));
        }

        else
        {
            NavigationViewItemBase invokedItemContainer = args.InvokedItemContainer;

            if (invokedItemContainer.Tag is string itemTag)
            {
                if (string.IsNullOrWhiteSpace(itemTag))
                {
                    return;
                }

                // Explicit map instead of Type.GetType, which breaks under trimming.
                if (PageMap.TryGetValue(itemTag, out Type? pageType))
                {
                    ContentFrame.Navigate(pageType);
                }
            }
        }
    }

    private void ContentFrame_Loaded(object sender, RoutedEventArgs e)
    {
        if (ContentFrame.SourcePageType is null)
        {
            ContentFrame.Navigate(typeof(Pages.HomePage));
        }
    }
}
