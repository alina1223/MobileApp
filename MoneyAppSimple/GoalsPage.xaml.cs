using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MoneyAppSimple
{
    public partial class GoalsPage : ContentPage
    {
        private DateTime? _pendingGoalDeadline;

        public GoalsPage()
        {
            InitializeComponent();
            LoadGoals();

            TransactionManager.OnDataChanged += OnGoalsDataChanged;
        }

        private void OnGoalDeadlineDateSelected(object sender, DateChangedEventArgs e)
        {
            _pendingGoalDeadline = e.NewDate.Date;
        }

        private void ApplyTheme()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("BackgroundColor"))
            {
                BackgroundColor = (Color)Application.Current.Resources["BackgroundColor"];
                ForceLayout();
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadGoals();
            ApplyTheme();
        }

        private void OnGoalsDataChanged(object sender, EventArgs e)
        {
            LoadGoals();
        }

        private void LoadGoals()
        {
            ActiveGoalsList.Children.Clear();
            CompletedGoalsList.Children.Clear();

            var activeGoals = TransactionManager.GetActiveGoals();
            var completedGoals = TransactionManager.GetCompletedGoals();

            ActiveGoalsCount.Text = $"{activeGoals.Count} obiective";
            CompletedGoalsCount.Text = $"{completedGoals.Count} obiective";

            if (activeGoals.Count > 0)
            {
                NoGoalsLabel.IsVisible = false;
                foreach (var goal in activeGoals)
                {
                    ActiveGoalsList.Children.Add(CreateGoalCard(goal));
                }
            }
            else
            {
                NoGoalsLabel.IsVisible = true;
            }

            if (completedGoals.Count > 0)
            {
                NoCompletedGoalsLabel.IsVisible = false;
                foreach (var goal in completedGoals)
                {
                    CompletedGoalsList.Children.Add(CreateGoalCard(goal));
                }
            }
            else
            {
                NoCompletedGoalsLabel.IsVisible = true;
            }
        }

        private Frame CreateGoalCard(Goal goal)
        {
            var progress = (double)goal.ProgressPercentage / 100;

            // Folosește StatusColor pentru progress bar
            var progressColor = goal.StatusColor;

            // Folosește TitleColor pentru titlu
            var titleColor = goal.TitleColor;

            // Folosește PercentageColor pentru procente
            var percentageColor = goal.PercentageColor;

            var frame = new Frame
            {
                Padding = 20,
                CornerRadius = 15,
                BackgroundColor = GetCardBackgroundColor(),
                HasShadow = false,
                BorderColor = GetBorderColor()
            };

            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                ColumnSpacing = 15,
                RowSpacing = 8
            };

            // Icon
            var iconFrame = new Frame
            {
                BackgroundColor = goal.IsCompleted ? Color.FromArgb("#10B981") : goal.Color,
                CornerRadius = 10,
                Padding = 10,
                WidthRequest = 44,
                HeightRequest = 44
            };

            var iconLabel = new Label
            {
                Text = goal.Icon,
                FontSize = 18,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            iconFrame.Content = iconLabel;
            Grid.SetColumn(iconFrame, 0);
            Grid.SetRowSpan(iconFrame, 3);
            grid.Children.Add(iconFrame);

            // Title - Folosește TitleColor
            var titleLabel = new Label
            {
                Text = goal.Title,
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = titleColor
            };

            Grid.SetColumn(titleLabel, 1);
            Grid.SetRow(titleLabel, 0);
            grid.Children.Add(titleLabel);

            // Progress Bar - Folosește progressColor din StatusColor
            var progressBar = new ProgressBar
            {
                Progress = progress,
                ProgressColor = progressColor,
                BackgroundColor = GetBorderColor(),
                HeightRequest = 6
            };
            Grid.SetColumn(progressBar, 1);
            Grid.SetRow(progressBar, 1);
            grid.Children.Add(progressBar);

            // Amount Info
            var amountLabel = new Label
            {
                Text = goal.ProgressText,
                FontSize = 14,
                TextColor = GetSecondaryTextColor()
            };
            Grid.SetColumn(amountLabel, 1);
            Grid.SetRow(amountLabel, 2);
            grid.Children.Add(amountLabel);

            // Percentage - Folosește PercentageColor
            var percentageLabel = new Label
            {
                Text = $"{goal.ProgressPercentage:F0}%",
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = percentageColor,
                HorizontalOptions = LayoutOptions.End
            };
            Grid.SetColumn(percentageLabel, 2);
            Grid.SetRow(percentageLabel, 0);
            grid.Children.Add(percentageLabel);

            // Days Left/Status - Folosește StatusColor
            var statusLabel = new Label
            {
                Text = goal.DeadlineText,
                FontSize = 12,
                TextColor = goal.StatusColor,
                HorizontalOptions = LayoutOptions.End
            };
            Grid.SetColumn(statusLabel, 2);
            Grid.SetRow(statusLabel, 2);
            grid.Children.Add(statusLabel);

            frame.Content = grid;

            // Adaugă tap gesture pentru editare
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += async (s, e) => await OnGoalTapped(goal);
            frame.GestureRecognizers.Add(tapGesture);

            return frame;
        }

        // Metode helper pentru a obține culorile din resurse
        private Color GetCardBackgroundColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("CardBackground"))
            {
                return (Color)Application.Current.Resources["CardBackground"];
            }
            return Colors.White;
        }

        private Color GetBorderColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("BorderColor"))
            {
                return (Color)Application.Current.Resources["BorderColor"];
            }
            return Color.FromArgb("#E5E7EB");
        }

        private Color GetPrimaryTextColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("PrimaryText"))
            {
                return (Color)Application.Current.Resources["PrimaryText"];
            }
            return Color.FromArgb("#1F2937");
        }

        private Color GetSecondaryTextColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("SecondaryText"))
            {
                return (Color)Application.Current.Resources["SecondaryText"];
            }
            return Color.FromArgb("#6B7280");
        }

        private async Task OnGoalTapped(Goal goal)
        {
            var action = await DisplayActionSheet(
                $"Obiectiv: {goal.Title}",
                "Anulează",
                null,
                "Adaugă bani",
                "Editează",
                "Marchează ca completat",
                "Șterge");

            if (action == "Adaugă bani")
            {
                await AddMoneyToGoal(goal);
            }
            else if (action == "Editează")
            {
                await EditGoal(goal);
            }
            else if (action == "Marchează ca completat")
            {
                goal.IsCompleted = true;
                goal.CompletedDate = DateTime.Now;
                TransactionManager.UpdateGoal(goal);
            }
            else if (action == "Șterge")
            {
                var confirm = await DisplayAlert("Șterge obiectiv",
                    $"Sigur dorești să ștergi obiectivul '{goal.Title}'?",
                    "Șterge", "Anulează");

                if (confirm)
                {
                    TransactionManager.DeleteGoal(goal.Id);
                }
            }
        }

        // NOUA METODĂ: Adaugă bani la obiectiv
        private async Task AddMoneyToGoal(Goal goal)
        {
            var currentCurrency = CurrencyManager.CurrentCurrency;
            var currentCurrencySymbol = CurrencyManager.GetCurrencySymbol(currentCurrency);

            var amountToAdd = await DisplayPromptAsync(
                "Adaugă bani la obiectiv",
                $"Introdu suma pe care vrei să o adaugi ({currentCurrencySymbol}):",
                "Adaugă",
                "Anulează",
                "0",
                maxLength: -1,
                keyboard: Keyboard.Numeric);

            if (!string.IsNullOrWhiteSpace(amountToAdd) && decimal.TryParse(amountToAdd, out decimal amountInCurrentCurrency))
            {
                if (amountInCurrentCurrency <= 0)
                {
                    await DisplayAlert("Eroare", "Introdu o sumă pozitivă!", "OK");
                    return;
                }

                // Convertim DIN moneda curentă ÎN MDL pentru stocare
                var amountInMDL = CurrencyManager.ConvertToMDL(amountInCurrentCurrency, currentCurrency);

                // Adaugă suma la obiectiv
                goal.CurrentAmount += amountInMDL;

                // Verifică dacă obiectivul este complet
                if (goal.CurrentAmount >= goal.TargetAmount && !goal.IsCompleted)
                {
                    goal.IsCompleted = true;
                    goal.CompletedDate = DateTime.Now;
                }

                TransactionManager.UpdateGoal(goal);

                await DisplayAlert("✅ Succes",
                    $"Ai adăugat {amountInCurrentCurrency:N2} {currentCurrencySymbol} la obiectiv!\n\n" +
                    $"Total strâns: {CurrencyManager.FormatCurrency(goal.CurrentAmount)}\n" +
                    $"Progres: {goal.ProgressPercentage:F1}%",
                    "OK");
            }
        }

        private async Task EditGoal(Goal goal)
        {
            var currentCurrency = CurrencyManager.CurrentCurrency;
            var currentCurrencySymbol = CurrencyManager.GetCurrencySymbol(currentCurrency);

            var newTitle = await DisplayPromptAsync(
                "Editează obiectiv",
                "Titlul obiectivului:",
                "Salvează",
                "Anulează",
                goal.Title);

            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                // Afișează suma curentă convertită DIN MDL ÎN moneda curentă
                var currentTargetInCurrency = CurrencyManager.ConvertFromMDL(goal.TargetAmount, currentCurrency);

                var newAmount = await DisplayPromptAsync(
                    "Suma țintă",
                    $"Suma totală necesară ({currentCurrencySymbol}):",
                    "Salvează",
                    "Anulează",
                    currentTargetInCurrency.ToString("F2"),
                    maxLength: -1,
                    keyboard: Keyboard.Numeric);

                if (!string.IsNullOrWhiteSpace(newAmount) && decimal.TryParse(newAmount, out decimal targetInCurrentCurrency))
                {
                    // Convertim DIN moneda curentă ÎN MDL pentru stocare
                    var targetAmountInMDL = CurrencyManager.ConvertToMDL(targetInCurrentCurrency, currentCurrency);

                    // Afișează suma curentă convertită DIN MDL ÎN moneda curentă
                    var currentAmountInCurrency = CurrencyManager.ConvertFromMDL(goal.CurrentAmount, currentCurrency);

                    var currentAmount = await DisplayPromptAsync(
                        "Suma strânsă",
                        $"Suma deja strânsă ({currentCurrencySymbol}):",
                        "Salvează",
                        "Anulează",
                        currentAmountInCurrency.ToString("F2"),
                        maxLength: -1,
                        keyboard: Keyboard.Numeric);

                    if (!string.IsNullOrWhiteSpace(currentAmount) && decimal.TryParse(currentAmount, out decimal currentInCurrentCurrency))
                    {
                        // Convertim DIN moneda curentă ÎN MDL pentru stocare
                        var currentAmountInMDL = CurrencyManager.ConvertToMDL(currentInCurrentCurrency, currentCurrency);

                        goal.Title = newTitle;
                        goal.TargetAmount = targetAmountInMDL;
                        goal.CurrentAmount = currentAmountInMDL;

                        TransactionManager.UpdateGoal(goal);

                        await DisplayAlert("Succes",
                            $"Obiectivul a fost actualizat!\n\n" +
                            $"Suma țintă: {targetInCurrentCurrency:N2} {currentCurrencySymbol}\n" +
                            $"Suma strânsă: {currentInCurrentCurrency:N2} {currentCurrencySymbol}",
                            "OK");
                    }
                }
            }
        }

        private async void OnAddGoalClicked(object sender, EventArgs e)
        {
            // Folosește CurrencyManager.CurrentCurrency pentru a obține moneda curentă
            var currentCurrency = CurrencyManager.CurrentCurrency;
            var currentCurrencySymbol = CurrencyManager.GetCurrencySymbol(currentCurrency);

            // If user hasn't picked a deadline yet, show the inline calendar picker first.
            if (_pendingGoalDeadline is null)
            {
                GoalDeadlinePicker.Date = DateTime.Today.AddMonths(6);
                GoalDeadlinePicker.IsVisible = true;
                GoalDeadlinePickerLabel.IsVisible = true;
                await DisplayAlert("Data țintă", "Selectează data țintă din calendar, apoi apasă din nou pe 'Adaugă obiectiv nou'.", "OK");
                return;
            }

            var dueDate = _pendingGoalDeadline.Value;

            var title = await DisplayPromptAsync(
                "Adaugă obiectiv nou",
                "Titlul obiectivului:",
                "Continuă",
                "Anulează");

            if (!string.IsNullOrWhiteSpace(title))
            {
                var targetAmount = await DisplayPromptAsync(
                    "Suma țintă",
                    $"Suma totală necesară ({currentCurrencySymbol}):",
                    "Continuă",
                    "Anulează",
                    // Valoare implicită în moneda curentă (ex: 1000 EUR)
                    "1000",
                    maxLength: -1,
                    keyboard: Keyboard.Numeric);

                if (!string.IsNullOrWhiteSpace(targetAmount) && decimal.TryParse(targetAmount, out decimal targetInCurrentCurrency))
                {
                    // Convertim DIN moneda curentă ÎN MDL pentru stocare
                    var targetAmountInMDL = CurrencyManager.ConvertToMDL(targetInCurrentCurrency, currentCurrency);

                    var currentAmount = await DisplayPromptAsync(
                        "Suma strânsă",
                        $"Suma deja strânsă ({currentCurrencySymbol}):",
                        "Adaugă",
                        "Anulează",
                        // Valoare implicită 0 în moneda curentă
                        "0",
                        maxLength: -1,
                        keyboard: Keyboard.Numeric);

                    if (!string.IsNullOrWhiteSpace(currentAmount) && decimal.TryParse(currentAmount, out decimal currentInCurrentCurrency))
                    {
                        // Convertim DIN moneda curentă ÎN MDL pentru stocare
                        var currentAmountInMDL = CurrencyManager.ConvertToMDL(currentInCurrentCurrency, currentCurrency);

                        var icons = new[] { "💰", "🏠", "🚗", "✈️", "🎓", "💻", "📱", "🏖️", "🎁", "💍" };
                        var colors = new[]
                        {
                    "#10B981", "#3B82F6", "#8B5CF6", "#EC4899", "#F59E0B",
                    "#EF4444", "#06B6D4", "#84CC16", "#F97316", "#8B5CF6"
                };

                        var random = new Random();
                        var icon = icons[random.Next(icons.Length)];
                        var color = Color.FromArgb(colors[random.Next(colors.Length)]);

                        var newGoal = new Goal
                        {
                            Title = title,
                            Description = "Obiectiv financiar personal",
                            TargetAmount = targetAmountInMDL,
                            CurrentAmount = currentAmountInMDL,
                            Deadline = dueDate,
                            Icon = icon,
                            Color = color
                        };

                        // reset inline deadline picker state
                        _pendingGoalDeadline = null;
                        GoalDeadlinePicker.IsVisible = false;
                        GoalDeadlinePickerLabel.IsVisible = false;

                        TransactionManager.AddGoal(newGoal);

                        await DisplayAlert("✅ Succes",
                            $"Obiectivul a fost adăugat!\n\n" +
                            $"Suma țintă: {targetInCurrentCurrency:N2} {currentCurrencySymbol}\n" +
                            $"Suma strânsă: {currentInCurrentCurrency:N2} {currentCurrencySymbol}",
                            "OK");
                    }
                }
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            TransactionManager.OnDataChanged -= OnGoalsDataChanged;
        }
    }
}