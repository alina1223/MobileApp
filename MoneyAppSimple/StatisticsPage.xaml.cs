using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MoneyAppSimple
{
    public partial class StatisticsPage : ContentPage
    {
        public StatisticsPage()
        {
            InitializeComponent();
            LoadStatistics();

            // Ascultă schimbările
            TransactionManager.OnDataChanged += OnTransactionDataChanged;
            CurrencyManager.OnCurrencyChanged += OnCurrencyChanged;
            ThemeManager.OnThemeChanged += OnThemeChanged;
            ThemeManager.OnResourcesChanged += OnResourcesChanged;

            ApplyTheme();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadStatistics();
            ApplyTheme();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            TransactionManager.OnDataChanged -= OnTransactionDataChanged;
            CurrencyManager.OnCurrencyChanged -= OnCurrencyChanged;
            ThemeManager.OnThemeChanged -= OnThemeChanged;
            ThemeManager.OnResourcesChanged -= OnResourcesChanged;
        }

        private void OnThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void OnResourcesChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    if (Application.Current?.Resources != null)
                    {
                        if (Application.Current.Resources.TryGetValue("BackgroundColor", out var bgColor))
                        {
                            BackgroundColor = (Color)bgColor;
                        }

                        ForceLayout();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error applying theme: {ex.Message}");
                }
            });
        }

        private void OnTransactionDataChanged(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void OnCurrencyChanged(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            // Update summary cu CurrencyManager
            TotalIncomeLabel.Text = CurrencyManager.FormatCurrency(TransactionManager.TotalIncome);
            TotalExpensesLabel.Text = CurrencyManager.FormatCurrency(TransactionManager.TotalExpenses);
            CurrentBalanceLabel.Text = CurrencyManager.FormatCurrency(TransactionManager.CurrentBalance);
            TotalTransactionsLabel.Text = TransactionManager.Transactions.Count.ToString();

            // Load expense distribution
            LoadExpenseDistribution();

            // Load income distribution
            LoadIncomeDistribution();
        }

        private void LoadExpenseDistribution()
        {
            ExpensesList.Children.Clear();
            var expensesByCategory = TransactionManager.GetCategorySummary(false);

            if (expensesByCategory.Count > 0)
            {
                NoExpensesLabel.IsVisible = false;
                decimal totalExpenses = TransactionManager.TotalExpenses;

                foreach (var category in expensesByCategory.OrderByDescending(x => x.Value))
                {
                    decimal percentage = totalExpenses > 0 ? (category.Value / totalExpenses) * 100 : 0;

                    var categoryCard = CreateCategoryCard(
                        category.Key,
                        category.Value,
                        percentage,
                        GetCategoryColor(category.Key),
                        false);

                    ExpensesList.Children.Add(categoryCard);
                }
            }
            else
            {
                NoExpensesLabel.IsVisible = true;
            }
        }

        private void LoadIncomeDistribution()
        {
            IncomeList.Children.Clear();
            var incomeByCategory = TransactionManager.GetCategorySummary(true);

            if (incomeByCategory.Count > 0)
            {
                NoIncomeLabel.IsVisible = false;
                decimal totalIncome = TransactionManager.TotalIncome;

                foreach (var category in incomeByCategory.OrderByDescending(x => x.Value))
                {
                    decimal percentage = totalIncome > 0 ? (category.Value / totalIncome) * 100 : 0;

                    var categoryCard = CreateCategoryCard(
                        category.Key,
                        category.Value,
                        percentage,
                        Color.FromArgb("#10B981"),
                        true);

                    IncomeList.Children.Add(categoryCard);
                }
            }
            else
            {
                NoIncomeLabel.IsVisible = true;
            }
        }

        private Border CreateCategoryCard(string category, decimal amount, decimal percentage, Color color, bool isIncome)
        {
            var border = new Border
            {
                Padding = new Thickness(15),
                Stroke = (Color)Application.Current.Resources["BorderColor"],
                StrokeThickness = 1,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(12) },
                BackgroundColor = (Color)Application.Current.Resources["CardBackground"],
                Shadow = new Shadow
                {
                    Brush = Brush.Black,
                    Offset = new Point(0, 1),
                    Opacity = 0.05f,
                    Radius = 2
                }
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
                    new RowDefinition { Height = GridLength.Auto }
                },
                ColumnSpacing = 15,
                RowSpacing = 5
            };

            // Icon
            var iconLabel = new Label
            {
                Text = GetCategoryIcon(category),
                FontSize = 20,
                VerticalOptions = LayoutOptions.Center
            };
            Grid.SetColumn(iconLabel, 0);
            Grid.SetRowSpan(iconLabel, 2);
            grid.Children.Add(iconLabel);

            // Category Name
            var categoryLabel = new Label
            {
                Text = category,
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.End,
                TextColor = (Color)Application.Current.Resources["PrimaryText"]
            };
            Grid.SetColumn(categoryLabel, 1);
            Grid.SetRow(categoryLabel, 0);
            grid.Children.Add(categoryLabel);

            // Progress Bar Container
            var progressBorder = new Border
            {
                BackgroundColor = (Color)Application.Current.Resources["BorderColor"],
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(4) },
                HeightRequest = 8
            };

            // Conversie corectă la float
            float width = (float)(percentage * 1.5m);
            var progressBar = new BoxView
            {
                BackgroundColor = color,
                HeightRequest = 8,
                WidthRequest = width,
                CornerRadius = 4
            };

            progressBorder.Content = progressBar;
            Grid.SetColumn(progressBorder, 1);
            Grid.SetRow(progressBorder, 1);
            grid.Children.Add(progressBorder);

            // Amount and Percentage
            var amountStack = new VerticalStackLayout
            {
                Spacing = 2,
                HorizontalOptions = LayoutOptions.End
            };

            // Folosește CurrencyManager pentru formatare
            amountStack.Children.Add(new Label
            {
                Text = CurrencyManager.FormatCurrency(amount),
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = isIncome ? (Color)Application.Current.Resources["SuccessColor"] : (Color)Application.Current.Resources["DangerColor"]
            });

            amountStack.Children.Add(new Label
            {
                Text = $"{percentage:F1}%",
                FontSize = 12,
                TextColor = (Color)Application.Current.Resources["SecondaryText"]
            });

            Grid.SetColumn(amountStack, 2);
            Grid.SetRowSpan(amountStack, 2);
            grid.Children.Add(amountStack);

            border.Content = grid;
            return border;
        }

        private string GetCategoryIcon(string category)
        {
            return category switch
            {
                "Salariu" => "💰",
                "Freelance" => "💼",
                "Mâncare" => "🛒",
                "Divertisment" => "🎬",
                "Transport" => "🚗",
                "Utilități" => "🏠",
                "Sănătate" => "🏥",
                "Cumpărături" => "🛍️",
                _ => "💳"
            };
        }

        private Color GetCategoryColor(string category)
        {
            return category switch
            {
                "Mâncare" => (Color)Application.Current.Resources["FoodColor"],
                "Transport" => (Color)Application.Current.Resources["TransportColor"],
                "Divertisment" => (Color)Application.Current.Resources["EntertainmentColor"],
                "Utilități" => (Color)Application.Current.Resources["UtilitiesColor"],
                "Sănătate" => (Color)Application.Current.Resources["HealthColor"],
                "Cumpărături" => (Color)Application.Current.Resources["ShoppingColor"],
                _ => (Color)Application.Current.Resources["OtherColor"]
            };
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;

            // Animație de rotație
            await button.RotateTo(360, 500);
            button.Rotation = 0;

            LoadStatistics();

            await DisplayAlert("✅ Actualizat",
                "Statisticile au fost actualizate cu succes!",
                "OK");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert(LocalizationManager.GetTranslation("Logout"),
                $"{LocalizationManager.GetTranslation("LogoutConfirm")}\n\n" +
                "⚠️ ATENȚIE: Toate datele vor fi șterse permanent!\n" +
                "• Toate tranzacțiile\n" +
                "• Toate obiectivele\n" +
                "• Toate setările (în afară de temă)\n\n" +
                LocalizationManager.GetTranslation("Continue"),
                LocalizationManager.GetTranslation("Logout"),
                LocalizationManager.GetTranslation("Cancel"));

            if (confirm)
            {
                // Confirmare finală pentru ștergere totală
                var finalConfirm = await DisplayAlert("Confirmare finală",
                    "Sigur dorești să ștergi TOATE datele și să resetezi aplicația?\n\n" +
                    "Această acțiune este IRREVERSIBILĂ!",
                    "DA, ȘTERGE TOT",
                    "ANULEAZĂ");

                if (finalConfirm)
                {
                    // Șterge toate datele
                    await ResetAllData();

                    // Salvează
                    TransactionManager.AutoSave();

                    // Mesaj de succes
                    await DisplayAlert("✅ Reset complet",
                        "Aplicația a fost resetată cu succes!\n\n" +
                        "• Toate tranzacțiile au fost șterse\n" +
                        "• Toate obiectivele au fost șterse\n" +
                        "• Balanța a fost resetată la zero\n" +
                        "• Numele a fost resetat la 'Utilizator'",
                        "OK");

                    // Navighează înapoi la pagina principală pentru a vedea schimbările
                    await Shell.Current.GoToAsync("//MainPage");
                }
            }
        }

        private async Task ResetAllData()
        {
            try
            {
                // 1. Resetează toate datele prin TransactionManager
                TransactionManager.ResetAllData();

                // 2. Șterge toate preferințele (în afară de tema curentă)
                var currentTheme = Preferences.Get("AppTheme", "Light");

                // Șterge toate preferințele
                Preferences.Clear();

                // Restaurează doar tema
                Preferences.Set("AppTheme", currentTheme);

                // 3. Resetează managerii
                ThemeManager.Initialize(); // Reinițializează tema

                // 4. Încarcă date demo (opțional - dacă vrei aplicație goală, scoate asta)
                TransactionManager.ReloadDemoData();

                // 5. Forțează reîncărcarea datelor în toate paginile
                TransactionManager.NotifyDataChanged(); // ← SCHIMBĂ AICI

                Console.WriteLine("✅ Toate datele au fost resetate!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la resetare date: {ex.Message}");
                await DisplayAlert("Eroare",
                    $"A apărut o eroare la resetarea datelor: {ex.Message}",
                    "OK");
            }
        }
    }
}