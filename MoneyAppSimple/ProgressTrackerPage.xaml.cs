using System;

namespace MoneyAppSimple;

public partial class ProgressTrackerPage : ContentPage
{
    public ProgressTrackerPage()
    {
        InitializeComponent();
		DateText.Text = (string)Application.Current.Resources["ProgressTracker_Date_Today"];
		UpdateProgress(0);
        UpdateModeUI(isIndeterminate: false);
    }

    void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        if (IndeterminateRadio.IsChecked)
            return;

        UpdateProgress(e.NewValue);
    }

    void OnModeChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!e.Value)
            return;

        UpdateModeUI(isIndeterminate: IndeterminateRadio.IsChecked);

        if (!IndeterminateRadio.IsChecked)
            UpdateProgress(ProgressSlider.Value);
    }

    void OnPickDateClicked(object sender, EventArgs e)
    {
        DatePicker.IsVisible = true;
        DatePicker.Focus();
    }

    void OnDateSelected(object sender, DateChangedEventArgs e)
    {
		DateText.Text = $"{e.NewDate:dd/MM/yyyy}";
		UpdateDaysRemaining(e.NewDate);
        DatePicker.IsVisible = false;
    }

    void OnResetClicked(object sender, EventArgs e)
    {
        ProgressSlider.Value = 0;
        UpdateProgress(0);
		DateText.Text = (string)Application.Current.Resources["ProgressTracker_Date_Today"];
		DaysRemainingText.IsVisible = false;
    }

    async void OnSettingsClicked(object sender, EventArgs e)
    {
		if (!FragmentContainer.IsVisible)
		{
			FragmentContainer.Content = new SettingsFragmentView();
			FragmentContainer.IsVisible = true;
			return;
		}

		FragmentContainer.IsVisible = false;
		FragmentContainer.Content = null;
    }

    void UpdateProgress(double progress)
    {
        var normalized = Math.Clamp(progress, 0, 100) / 100.0;
        DeterminateProgress.Progress = normalized;
        ProgressText.Text = $"{(int)Math.Round(progress)}%";
    }

    void UpdateModeUI(bool isIndeterminate)
    {
        IndeterminateIndicator.IsVisible = isIndeterminate;
        IndeterminateIndicator.IsRunning = isIndeterminate;

        DeterminateProgress.IsVisible = !isIndeterminate;
        ProgressSlider.IsEnabled = !isIndeterminate;

		if (isIndeterminate)
		{
			ProgressText.Text = (string)Application.Current.Resources["ProgressTracker_Loading"];
		}
		else
		{
			UpdateProgress(ProgressSlider.Value);
		}
    }

	void UpdateDaysRemaining(DateTime targetDate)
	{
		var today = DateTime.Today;
		var days = (targetDate.Date - today).Days;
		days = Math.Max(0, days);
		var prefix = (string)Application.Current.Resources["ProgressTracker_DaysRemaining"];
		DaysRemainingText.Text = $"{prefix} {days}";
		DaysRemainingText.IsVisible = true;
	}
}
