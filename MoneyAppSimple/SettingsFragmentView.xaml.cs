using System;

namespace MoneyAppSimple;

public partial class SettingsFragmentView : ContentView
{
    public SettingsFragmentView()
    {
        InitializeComponent();
    }

    async void OnOpenSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SettingsPage");
    }
}
