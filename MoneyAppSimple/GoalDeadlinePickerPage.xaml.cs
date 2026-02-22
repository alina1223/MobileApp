namespace MoneyAppSimple;

public partial class GoalDeadlinePickerPage : ContentPage
{
    readonly TaskCompletionSource<DateTime?> _tcs = new();

    public GoalDeadlinePickerPage(DateTime? initialDate = null)
    {
        InitializeComponent();
        DeadlinePicker.Date = (initialDate ?? DateTime.Today.AddMonths(6)).Date;
    }

    public Task<DateTime?> WaitForResultAsync() => _tcs.Task;

    void OnCancelClicked(object sender, EventArgs e)
    {
        _tcs.TrySetResult(null);
        Navigation.PopModalAsync();
    }

    void OnOkClicked(object sender, EventArgs e)
    {
        _tcs.TrySetResult(DeadlinePicker.Date);
        Navigation.PopModalAsync();
    }
}
