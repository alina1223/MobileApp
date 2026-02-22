using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace MoneyAppSimple
{
    public partial class TransactionsPage : ContentPage
    {
        private ObservableCollection<Transaction> _transactions;
        private ObservableCollection<Transaction> _filteredTransactions;
        private string _currentFilter = "Toate";

        public TransactionsPage()
        {
            InitializeComponent();
            LoadTransactions();

            TransactionManager.OnDataChanged += OnTransactionDataChanged;
            ThemeManager.OnThemeChanged += OnThemeChanged;
            ThemeManager.OnResourcesChanged += OnResourcesChanged;

            // Aplică tema imediat
            ApplyTheme();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadTransactions();
            ApplyTheme();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            TransactionManager.OnDataChanged -= OnTransactionDataChanged;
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

        private void LoadTransactions()
        {
            _transactions = new ObservableCollection<Transaction>(TransactionManager.Transactions);
            _filteredTransactions = new ObservableCollection<Transaction>(_transactions);

            TransactionsList.ItemsSource = _filteredTransactions;
            UpdateTransactionsCount();
        }

        private void UpdateTransactionsCount()
        {
            TransactionsCountLabel.Text = $"{_filteredTransactions.Count} tranzacții în total";
        }

        private void OnTransactionDataChanged(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private async void OnAddTransactionClicked(object sender, EventArgs e)
        {
            var action = await DisplayActionSheet(
                "Adaugă tranzacție",
                "Anulează",
                null,
                "Venit",
                "Cheltuială");

            if (action == "Venit")
            {
                await Navigation.PushAsync(new AddTransactionPage(TransactionType.Income));
            }
            else if (action == "Cheltuială")
            {
                await Navigation.PushAsync(new AddTransactionPage(TransactionType.Expense));
            }
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            string searchTerm = await DisplayPromptAsync(
                "Caută tranzacții",
                "Introdu descrierea sau categoria:",
                "Caută",
                "Anulează");

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var results = _transactions.Where(t =>
                    t.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    t.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

                _filteredTransactions.Clear();
                foreach (var item in results)
                {
                    _filteredTransactions.Add(item);
                }
                UpdateTransactionsCount();
            }
        }

        private async void OnFilterClicked(object sender, EventArgs e)
        {
            var categories = TransactionManager.Transactions
                .Select(t => t.Category)
                .Distinct()
                .ToList();

            var filterOptions = new List<string> { "Toate", "Venituri", "Cheltuieli" };
            filterOptions.AddRange(categories);

            var selectedFilter = await DisplayActionSheet(
                "Filtrează tranzacțiile",
                "Anulează",
                null,
                filterOptions.ToArray());

            if (selectedFilter != null && selectedFilter != "Anulează")
            {
                _currentFilter = selectedFilter;
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            _filteredTransactions.Clear();

            IEnumerable<Transaction> filteredList;

            if (_currentFilter == "Toate")
            {
                filteredList = _transactions;
            }
            else if (_currentFilter == "Venituri")
            {
                filteredList = _transactions.Where(t => t.Type == TransactionType.Income);
            }
            else if (_currentFilter == "Cheltuieli")
            {
                filteredList = _transactions.Where(t => t.Type == TransactionType.Expense);
            }
            else
            {
                filteredList = _transactions.Where(t => t.Category == _currentFilter);
            }

            foreach (var item in filteredList)
            {
                _filteredTransactions.Add(item);
            }

            UpdateTransactionsCount();
        }
    }
}