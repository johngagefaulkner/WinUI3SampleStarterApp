using System;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SampleStarterApp;

public sealed partial class MainPage : Page
{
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

                var pageName = $"SampleStarterApp.Pages.{itemTag}";
                var pageType = Type.GetType(pageName);

                if (pageType != null)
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
