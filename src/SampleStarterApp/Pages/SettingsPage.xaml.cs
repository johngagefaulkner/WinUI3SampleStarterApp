using System;
using System.Text;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SampleStarterApp.Pages;

public sealed partial class SettingsPage : Page
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        ThemeSelectorRadioButtonsGroup.SelectedIndex = App.GetAppTheme() switch
        {
            ElementTheme.Light => 1,
            ElementTheme.Dark => 2,
            _ => 0
        };
    }

    private void ThemeSelectorRadioButtonsGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ElementTheme selectedTheme = ThemeSelectorRadioButtonsGroup.SelectedIndex switch
        {
            0 => ElementTheme.Default,
            1 => ElementTheme.Light,
            2 => ElementTheme.Dark,
            _ => ElementTheme.Default
        };

        App.SetAppTheme(selectedTheme);
    }
}
