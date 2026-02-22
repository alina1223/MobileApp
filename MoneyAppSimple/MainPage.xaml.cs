using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
// using MoneyAppSimple.Pages; // Удалите или закомментируйте строку, если папка Pages отсутствует или не используется

namespace MoneyAppSimple
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Transaction> _recentTransactions;

        public string WelcomeText => LocalizationManager.GetTranslation("Welcome");
        public string BalanceTitleText => LocalizationManager.GetTranslation("TotalBalance");
        public string IncomeText => LocalizationManager.GetTranslation("Income");
        public string ExpenseText => LocalizationManager.GetTranslation("Expenses");
        public string QuickActionsText => LocalizationManager.GetTranslation("QuickActions");
        public string AddText => LocalizationManager.GetTranslation("Add");
        public string TransactionsText => LocalizationManager.GetTranslation("Transactions");
        public string GoalsText => LocalizationManager.GetTranslation("Goals");
        public string RecentTransactionsText => LocalizationManager.GetTranslation("RecentTransactions");
        public string Last5TransactionsText => LocalizationManager.GetTranslation("Last5Transactions");
        public string ViewAllText => LocalizationManager.GetTranslation("ViewAll");

        public ObservableCollection<Transaction> RecentTransactions
        {
            get => _recentTransactions;
            set
            {
                _recentTransactions = value;
                OnPropertyChanged(nameof(RecentTransactions));
            }
        }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

            UserNameLabel.Text = TransactionManager.UserName;

            LoadData();

            TransactionManager.OnDataChanged += OnTransactionDataChanged;
            CurrencyManager.OnCurrencyChanged += OnCurrencyChanged;
            LocalizationManager.OnLanguageChanged += OnLanguageChanged;

            UpdateBalanceImmediately();
            ApplyTheme();
        }

        
        protected override void OnAppearing()
        {
            base.OnAppearing();

            Console.WriteLine("==================================");
            Console.WriteLine("📱 MainActivity - OnAppearing (onResume/onStart)");
            Console.WriteLine("⏰ Timp: " + DateTime.Now.ToString("HH:mm:ss"));
            Console.WriteLine("==================================");

            UserNameLabel.Text = TransactionManager.UserName;
            LoadData();
            UpdateBalanceImmediately();
            UpdateAllTexts();
            ApplyTheme();
        }

        
        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            Console.WriteLine("==================================");
            Console.WriteLine("😴 MainActivity - OnDisappearing (onPause/onStop)");
            Console.WriteLine("💾 Se salvează starea aplicației...");
            Console.WriteLine("⏰ Timp: " + DateTime.Now.ToString("HH:mm:ss"));
            Console.WriteLine("==================================");

            Preferences.Set("MainPageLastVisit", DateTime.Now.ToString());

            TransactionManager.OnDataChanged -= OnTransactionDataChanged;
            CurrencyManager.OnCurrencyChanged -= OnCurrencyChanged;
            LocalizationManager.OnLanguageChanged -= OnLanguageChanged;
            TransactionManager.AutoSave();
        }

        private void ApplyTheme()
        {
            // Aplică tema pe toate elementele
            BackgroundColor = (Color)Application.Current.Resources["BackgroundColor"];

            // Forțează actualizarea UI-ului
            ForceLayout();
        }

        private void UpdateBalanceImmediately()
        {
            TotalBalanceLabel.Text = CurrencyManager.FormatCurrency(TransactionManager.CurrentBalance);
        }

        private void LoadData()
        {
            TotalBalanceLabel.Text = CurrencyManager.FormatCurrency(TransactionManager.CurrentBalance);
            IncomeLabel.Text = CurrencyManager.FormatCurrency(TransactionManager.TotalIncome);
            ExpenseLabel.Text = CurrencyManager.FormatCurrency(TransactionManager.TotalExpenses);

            RecentTransactions = new ObservableCollection<Transaction>(
                TransactionManager.GetRecentTransactions(5));

            RecentTransactionsView.ItemsSource = RecentTransactions;
        }

        private void UpdateAllTexts()
        {
            Dispatcher.Dispatch(() =>
            {
                OnPropertyChanged(nameof(WelcomeText));
                OnPropertyChanged(nameof(BalanceTitleText));
                OnPropertyChanged(nameof(IncomeText));
                OnPropertyChanged(nameof(ExpenseText));
                OnPropertyChanged(nameof(QuickActionsText));
                OnPropertyChanged(nameof(AddText));
                OnPropertyChanged(nameof(TransactionsText));
                OnPropertyChanged(nameof(GoalsText));
                OnPropertyChanged(nameof(RecentTransactionsText));
                OnPropertyChanged(nameof(Last5TransactionsText));
                OnPropertyChanged(nameof(ViewAllText));

                // Actualizează label-urile direct
                WelcomeLabel.Text = WelcomeText;
                BalanceTitleLabel.Text = BalanceTitleText;
                IncomeTitleLabel.Text = IncomeText;
                ExpenseTitleLabel.Text = ExpenseText;
                QuickActionsLabel.Text = QuickActionsText;
                AddLabel.Text = AddText;
                TransactionsLabel.Text = TransactionsText;
                GoalsLabel.Text = GoalsText;
                RecentTransactionsLabel.Text = RecentTransactionsText;
                Last5TransactionsLabel.Text = Last5TransactionsText;
                ViewAllButton.Text = ViewAllText;
            });
        }

        private void OnTransactionDataChanged(object sender, EventArgs e)
        {
            // ACTUALIZEAZĂ ȘI NUMELE CÂND SE SCHIMBĂ DATELE
            Dispatcher.Dispatch(() =>
            {
                UserNameLabel.Text = TransactionManager.UserName;
            });

            LoadData();
        }

        private void OnCurrencyChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            UpdateAllTexts();
        }

        private async void OnEditNameClicked(object sender, EventArgs e)
        {
            var currentName = TransactionManager.UserName;

            var newName = await DisplayPromptAsync(
                LocalizationManager.GetTranslation("Edit"),
                LocalizationManager.GetTranslation("IntroduceNewName"),
                LocalizationManager.GetTranslation("Save"),
                LocalizationManager.GetTranslation("Cancel"),
                currentName,
                20);

            if (!string.IsNullOrWhiteSpace(newName) && newName != currentName)
            {
                TransactionManager.UpdateUserName(newName);
                UserNameLabel.Text = newName;

                TransactionManager.SaveData();

                await DisplayAlert(LocalizationManager.GetTranslation("Success"),
                    $"{LocalizationManager.GetTranslation("ProfileUpdated")}",
                    "OK");
            }
        }

        private async void OnAddTransaction(object sender, EventArgs e)
        {
            await AnimateButton(AddButton);

            var action = await DisplayActionSheet(
                LocalizationManager.GetTranslation("Add") + " " + LocalizationManager.GetTranslation("Transactions").ToLower(),
                LocalizationManager.GetTranslation("Cancel"),
                null,
                LocalizationManager.GetTranslation("Income"),
                LocalizationManager.GetTranslation("Expenses"));

            if (action == LocalizationManager.GetTranslation("Income"))
            {
                await Navigation.PushAsync(new AddTransactionPage(TransactionType.Income));
            }
            else if (action == LocalizationManager.GetTranslation("Expenses"))
            {
                await Navigation.PushAsync(new AddTransactionPage(TransactionType.Expense));
            }
        }

        private async void OnViewAllTransactions(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TransactionsPage());
        }

        private async void OnViewTransactions(object sender, EventArgs e)
        {
            await AnimateButton(TransactionsButton);
            await Shell.Current.GoToAsync("//TransactionsPage");
        }

        private async void OnViewGoals(object sender, EventArgs e)
        {
            await AnimateButton(GoalsButton);
            await Shell.Current.GoToAsync("//GoalsPage");
        }

        private async Task AnimateButton(Button button)
        {
            await button.ScaleTo(0.95, 100, Easing.CubicOut);
            await button.ScaleTo(1, 100, Easing.CubicIn);
        }
    }
}