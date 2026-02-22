using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MoneyAppSimple
{
    public partial class AddTransactionPage : ContentPage
    {
        private TransactionType _transactionType;
        private string _extraData; // Pentru datele primite prin putExtra()

        public AddTransactionPage(TransactionType type)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("➕ AddTransactionPage: Constructor apelat");
            Console.WriteLine("📱 Activitate nouă creată: AddTransactionPage");
            Console.WriteLine("📊 Tip tranzacție: " + type);
            Console.WriteLine("⏰ Timp: " + DateTime.Now.ToString("HH:mm:ss"));
            Console.WriteLine("==================================");

            _transactionType = type;

            InitializeComponent();
            InitializePage();
            ApplyTheme();
        }

        // Constructor cu parametru extra (pentru laborator - putExtra())
        public AddTransactionPage(TransactionType type, string extraData) : this(type)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("📨 AddTransactionPage: Constructor CU putExtra()");
            Console.WriteLine("🔑 Date primite prin Intent:");
            Console.WriteLine("   Extra: " + extraData);
            Console.WriteLine("==================================");

            _extraData = extraData;

            // Afișează datele primite (pentru demonstrație laborator)
            if (!string.IsNullOrEmpty(_extraData))
            {
                Console.WriteLine($"📨 Date primite prin putExtra(): {_extraData}");

                // Poți folosi datele pentru a pre-popula formularul
                // De exemplu: dacă extraData conține o sumă, o setăm
                if (_extraData.Contains("AMOUNT:") && decimal.TryParse(_extraData.Split(':')[1].Trim(), out decimal amount))
                {
                    AmountEntry.Text = amount.ToString();
                    Console.WriteLine($"💰 Sumă pre-populată din Extra: {amount}");
                }
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            Console.WriteLine("==================================");
            Console.WriteLine("📱 AddTransactionPage - OnAppearing");
            Console.WriteLine("👀 Activitatea devine vizibilă");
            Console.WriteLine("🔄 onRestoreInstanceState() - Se restaurează starea");
            Console.WriteLine("⏰ Timp: " + DateTime.Now.ToString("HH:mm:ss.fff"));
            Console.WriteLine("==================================");

            ApplyTheme();

            // Restaurare stare din onRestoreInstanceState
            RestoreSavedState();

            // Afișează mesajul primit prin Extra dacă există (pentru laborator)
            DisplayExtraDataIfExists();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            Console.WriteLine("==================================");
            Console.WriteLine("😴 AddTransactionPage - OnDisappearing");
            Console.WriteLine("👋 Activitatea se ascunde");
            Console.WriteLine("💾 onSaveInstanceState() - Se salvează starea");
            Console.WriteLine("⏰ Timp: " + DateTime.Now.ToString("HH:mm:ss.fff"));
            Console.WriteLine("==================================");

            // Salvare stare pentru onSaveInstanceState (pentru laborator)
            SaveStateForRestoration();
        }

        private void DisplayExtraDataIfExists()
        {
            if (!string.IsNullOrEmpty(_extraData))
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Task.Delay(300); // Mic delay pentru UX

                    await DisplayAlert("🎓 Laborator: Date primite prin putExtra()",
                        $"**Ați primit date de la activitatea anterioară:**\n\n" +
                        $"📝 **Conținut:** {_extraData}\n\n" +
                        "**În Android Native, aceste date s-ar obține cu:**\n" +
                        "```java\n" +
                        "// În MainActivity.java\n" +
                        "Intent intent = new Intent(this, AddTransactionActivity.class);\n" +
                        "intent.putExtra(\"MESSAGE\", \"" + _extraData + "\");\n" +
                        "startActivity(intent);\n\n" +
                        "// În AddTransactionActivity.java\n" +
                        "String extraData = getIntent().getStringExtra(\"MESSAGE\");\n" +
                        "```\n\n" +
                        "**În .NET MAUI:**\n" +
                        "```csharp\n" +
                        "// Transmitere prin parametru în constructor\n" +
                        "await Navigation.PushAsync(new AddTransactionPage(type, message));\n" +
                        "```",
                        "OK");
                });
            }
        }

        private void SaveStateForRestoration()
        {
            try
            {
                Console.WriteLine("💾 Salvarea stării formularului...");

                // Salvare stare în Preferences (SharedPreferences)
                Preferences.Set("AddTransaction_LastDescription", DescriptionEntry.Text ?? "");
                Preferences.Set("AddTransaction_LastAmount", AmountEntry.Text ?? "");

                if (CategoryPicker.SelectedItem != null)
                {
                    Preferences.Set("AddTransaction_LastCategory", CategoryPicker.SelectedItem.ToString() ?? "");
                }

                Preferences.Set("AddTransaction_LastDate", DatePicker.Date.ToString("yyyy-MM-dd"));
                Preferences.Set("AddTransaction_LastSaveTime", DateTime.Now.ToString());

                Console.WriteLine("✅ Stare salvată pentru onSaveInstanceState()");
                Console.WriteLine("   Descriere: " + (DescriptionEntry.Text ?? "[gol]"));
                Console.WriteLine("   Sumă: " + (AmountEntry.Text ?? "[gol]"));
                Console.WriteLine("   Data: " + DatePicker.Date.ToString("dd.MM.yyyy"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la salvare stare: {ex.Message}");
            }
        }

        private void RestoreSavedState()
        {
            try
            {
                Console.WriteLine("🔄 Restaurarea stării din onRestoreInstanceState()...");

                // Restaurează starea din Preferences
                var savedDesc = Preferences.Get("AddTransaction_LastDescription", "");
                var savedAmount = Preferences.Get("AddTransaction_LastAmount", "");
                var savedCategory = Preferences.Get("AddTransaction_LastCategory", "");
                var savedDate = Preferences.Get("AddTransaction_LastDate", "");
                var saveTime = Preferences.Get("AddTransaction_LastSaveTime", "");

                if (!string.IsNullOrEmpty(savedDesc))
                {
                    DescriptionEntry.Text = savedDesc;
                    Console.WriteLine("   ✓ Descriere restaurată: " + savedDesc);
                }

                if (!string.IsNullOrEmpty(savedAmount))
                {
                    AmountEntry.Text = savedAmount;
                    Console.WriteLine("   ✓ Sumă restaurată: " + savedAmount);
                }

                if (!string.IsNullOrEmpty(savedCategory) && CategoryPicker.ItemsSource != null)
                {
                    var categories = CategoryPicker.ItemsSource as List<string>;
                    if (categories != null && categories.Contains(savedCategory))
                    {
                        CategoryPicker.SelectedItem = savedCategory;
                        Console.WriteLine("   ✓ Categorie restaurată: " + savedCategory);
                    }
                }

                if (!string.IsNullOrEmpty(savedDate) && DateTime.TryParse(savedDate, out DateTime date))
                {
                    DatePicker.Date = date;
                    Console.WriteLine("   ✓ Data restaurată: " + date.ToString("dd.MM.yyyy"));
                }

                if (!string.IsNullOrEmpty(saveTime))
                {
                    Console.WriteLine("   ⏰ Ultima salvare: " + saveTime);
                }

                Console.WriteLine("✅ Stare restaurată din onRestoreInstanceState()");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la restaurare stare: {ex.Message}");
            }
        }

        private void ApplyTheme()
        {
            try
            {
                if (Application.Current?.Resources != null)
                {
                    BackgroundColor = (Color)Application.Current.Resources["BackgroundColor"];
                    ForceLayout();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error applying theme: {ex.Message}");
            }
        }

        private void InitializePage()
        {
            PageTitle.Text = _transactionType == TransactionType.Income
                ? "Adaugă Venit"
                : "Adaugă Cheltuială";

            AmountEntry.Placeholder = _transactionType == TransactionType.Income
                ? "Suma primită"
                : "Suma cheltuită";

            // Setează categoriile
            var categories = _transactionType == TransactionType.Income
                ? GetIncomeCategories()
                : GetExpenseCategories();

            CategoryPicker.ItemsSource = categories;
            DatePicker.Date = DateTime.Now;

            Console.WriteLine("🔧 Pagina inițializată:");
            Console.WriteLine("   Titlu: " + PageTitle.Text);
            Console.WriteLine("   Categorii disponibile: " + categories.Count);
        }

        private List<string> GetIncomeCategories()
        {
            return new List<string>
            {
                "Salariu",
                "Freelance",
                "Investiții",
                "Bonus",
                "Cadou",
                "Altele"
            };
        }

        private List<string> GetExpenseCategories()
        {
            return new List<string>
            {
                "Mâncare",
                "Transport",
                "Divertisment",
                "Utilități",
                "Sănătate",
                "Cumpărături",
                "Altele"
            };
        }

        private async void OnSaveTransaction(object sender, EventArgs e)
        {
            Console.WriteLine("💾 Apăsat buton Salvare Tranzacție");

            // Validare
            if (string.IsNullOrWhiteSpace(DescriptionEntry.Text))
            {
                await DisplayAlert("Eroare", "Introdu descrierea tranzacției!", "OK");
                return;
            }

            if (!decimal.TryParse(AmountEntry.Text, out decimal amount) || amount <= 0)
            {
                await DisplayAlert("Eroare", "Introdu o sumă validă!", "OK");
                return;
            }

            if (CategoryPicker.SelectedItem == null)
            {
                await DisplayAlert("Eroare", "Selectează o categorie!", "OK");
                return;
            }

            var selectedCategory = CategoryPicker.SelectedItem.ToString();
            var icon = GetCategoryIcon(selectedCategory);
            var color = _transactionType == TransactionType.Income
                ? Color.FromArgb("#10B981")
                : Color.FromArgb("#EF4444");

            Console.WriteLine($"📝 Tranzacție creată:");
            Console.WriteLine($"   Descriere: {DescriptionEntry.Text.Trim()}");
            Console.WriteLine($"   Sumă: {amount} MDL");
            Console.WriteLine($"   Categorie: {selectedCategory}");
            Console.WriteLine($"   Tip: {_transactionType}");

            // Creează tranzacția
            var transaction = new Transaction
            {
                Description = DescriptionEntry.Text.Trim(),
                Amount = amount,
                Category = selectedCategory,
                Date = DatePicker.Date,
                Type = _transactionType,
                Icon = icon,
                Color = color
            };

            // Adaugă tranzacția
            TransactionManager.AddTransaction(transaction);

            // Animație de succes
            var button = (Button)sender;
            await button.ScaleTo(0.95, 100);
            await button.ScaleTo(1, 100);

            // Confirmare
            await DisplayAlert("✅ Succes",
                $"Tranzacția a fost adăugată!\n\n" +
                $"Descriere: {transaction.Description}\n" +
                $"Sumă: {transaction.FormattedAmount}\n" +
                $"Categorie: {transaction.Category}\n" +
                $"Data: {transaction.Date:dd.MM.yyyy}",
                "OK");

            // Curăță starea salvată (pentru că tranzacția a fost salvată)
            ClearSavedState();

            Console.WriteLine("✅ Tranzacție salvată în baza de date");

            // Înapoi la pagina anterioară
            await Navigation.PopAsync();
        }

        private void ClearSavedState()
        {
            try
            {
                Preferences.Remove("AddTransaction_LastDescription");
                Preferences.Remove("AddTransaction_LastAmount");
                Preferences.Remove("AddTransaction_LastCategory");
                Preferences.Remove("AddTransaction_LastDate");
                Preferences.Remove("AddTransaction_LastSaveTime");

                Console.WriteLine("🧹 Stare salvată curățată (tranzacția a fost salvată)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la curățare stare: {ex.Message}");
            }
        }

        private string GetCategoryIcon(string category)
        {
            return category switch
            {
                "Salariu" => "💰",
                "Freelance" => "💼",
                "Investiții" => "📈",
                "Mâncare" => "🛒",
                "Transport" => "🚗",
                "Divertisment" => "🎬",
                "Utilități" => "🏠",
                "Sănătate" => "🏥",
                "Cumpărături" => "🛍️",
                "Bonus" => "🎁",
                "Cadou" => "🎁",
                _ => "💳"
            };
        }

        private async void OnCancel(object sender, EventArgs e)
        {
            Console.WriteLine("❌ Apăsat buton Anulare");
            await Navigation.PopAsync();
        }
    }
}

