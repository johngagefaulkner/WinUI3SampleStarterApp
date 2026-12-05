using System;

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
        string currentTag = ThemeSettings.Load().ToString();

        foreach (object item in ThemeSelectorRadioButtonsGroup.Items)
        {
            if (item is RadioButton { Tag: string tag } && tag == currentTag)
            {
                ThemeSelectorRadioButtonsGroup.SelectedItem = item;
                break;
            }
        }
    }

    private void ThemeSelectorRadioButtonsGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ThemeSelectorRadioButtonsGroup.SelectedItem is RadioButton { Tag: string tag } &&
            Enum.TryParse(tag, out ElementTheme selectedTheme) &&
            selectedTheme != App.GetAppTheme())
        {
            App.SetAppTheme(selectedTheme);
        }
    }
}
