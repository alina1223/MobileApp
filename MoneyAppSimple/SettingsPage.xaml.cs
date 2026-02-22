using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MoneyAppSimple
{
    public partial class SettingsPage : ContentPage
    {
        private const string UserEmailKey = "UserEmail";
        private const string UserAgeKey = "UserAge";
        private const string AutoTranslationKey = "UseAutoTranslation";
		private const string LabMessageKey = "LabMessage";
		private const string LabPriorityKey = "LabPriority";

        public SettingsPage()
        {
            InitializeComponent();

            // Încarcă datele utilizatorului
            LoadUserData();
            UpdateUI();

            // Abonează-te la evenimente
            ThemeManager.OnThemeChanged += OnThemeChanged;
            CurrencyManager.OnCurrencyChanged += OnCurrencyChanged;
            LocalizationManager.OnLanguageChanged += OnLanguageChanged;

            // Aplică tema imediat
            ApplyTheme();

			InitializeLabUi();

			MessagingCenter.Subscribe<SecondActivity, string>(this, IntentKeys.RESULT_STATUS,
				(sender, status) =>
				{
					MainThread.BeginInvokeOnMainThread(async () =>
					{
						await DisplayAlert("Rezultat", status, "OK");
					});
				});
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Reîncarcă datele la fiecare apariție
            LoadUserData();
            UpdateUI();
            ApplyTheme();
			RefreshLabUiFromPreferences();
        }

		private void InitializeLabUi()
		{
			LabPriorityPicker.ItemsSource = PriorityLevelExtensions.GetAllPriorityLevels();
			if (LabPriorityPicker.SelectedIndex < 0)
				LabPriorityPicker.SelectedIndex = 1;
		}

		private void RefreshLabUiFromPreferences()
		{
			var age = Preferences.Get(UserAgeKey, 0);
			LabAgeEntry.Text = age > 0 ? age.ToString() : string.Empty;

			LabMessageEntry.Text = Preferences.Get(LabMessageKey, string.Empty);

			var priority = Preferences.Get(LabPriorityKey, string.Empty);
			if (!string.IsNullOrWhiteSpace(priority))
				LabPriorityPicker.SelectedItem = priority;
		}

		private void PersistLabInputs()
		{
			Preferences.Set(LabMessageKey, LabMessageEntry.Text ?? string.Empty);
			Preferences.Set(LabPriorityKey, LabPriorityPicker.SelectedItem?.ToString() ?? string.Empty);

			if (int.TryParse(LabAgeEntry.Text, out var age) && age > 0)
				Preferences.Set(UserAgeKey, age);
		}

		private async void OnSendToSecondActivityClicked(object sender, EventArgs e)
		{
			PersistLabInputs();

			var message = LabMessageEntry.Text?.Trim() ?? string.Empty;
			var priority = LabPriorityPicker.SelectedItem?.ToString() ?? string.Empty;
			var age = Preferences.Get(UserAgeKey, 0);

			if (string.IsNullOrWhiteSpace(message) || age <= 0 || string.IsNullOrWhiteSpace(priority))
			{
				await DisplayAlert("Eroare",
					"Completează mesajul, vârsta și prioritatea înainte de trimitere.",
					"OK");
				return;
			}

			await Navigation.PushAsync(new SecondActivity(message, age, priority));
		}

		private async void OnLabOpenWebsiteClicked(object sender, EventArgs e)
		{
			await Launcher.OpenAsync(new Uri("https://www.ceiti.md"));
		}

		private async void OnLabOpenMapsClicked(object sender, EventArgs e)
		{
			var lat = 47.0163;
			var lon = 28.8052;
			var query = Uri.EscapeDataString("CEITI");
			var googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={lat},{lon}({query})";
			await Launcher.OpenAsync(googleMapsUrl);
		}

		private async void OnLabShareClicked(object sender, EventArgs e)
		{
			PersistLabInputs();
			var message = LabMessageEntry.Text?.Trim() ?? string.Empty;
			var priority = LabPriorityPicker.SelectedItem?.ToString() ?? string.Empty;
			var age = Preferences.Get(UserAgeKey, 0);

			await Share.Default.RequestAsync(new ShareTextRequest
			{
				Text = $"Mesaj: {message}\nVârsta: {age}\nPrioritate: {priority}",
				Title = "Partajare"
			});
		}

        private void LoadUserData()
        {
            // Încarcă numele din TransactionManager
            UserNameLabel.Text = TransactionManager.UserName;
            UserInitialsLabel.Text = TransactionManager.UserName.Length > 0
                ? TransactionManager.UserName[0].ToString().ToUpper()
                : "A";

            // Încarcă email-ul din Preferences
            var userEmail = Preferences.Get(UserEmailKey, "alexandru@example.com");
            UserEmailLabel.Text = userEmail;

			var userAge = Preferences.Get(UserAgeKey, 0);
			UserAgeLabel.Text = userAge > 0 ? $"Vârsta: {userAge}" : "Vârsta: -";
        }

        private void ApplyTheme()
        {
            // Aplică culoarea de fundal din resursele dinamice
            var backgroundColor = (Color)Application.Current.Resources["BackgroundColor"];
            var cardBackgroundColor = (Color)Application.Current.Resources["CardBackground"];
            var primaryTextColor = (Color)Application.Current.Resources["PrimaryText"];
            var secondaryTextColor = (Color)Application.Current.Resources["SecondaryText"];
            var borderColor = (Color)Application.Current.Resources["BorderColor"];
            var primaryColor = (Color)Application.Current.Resources["PrimaryColor"];

            // Actualizează culoarea de fundal a paginii
            BackgroundColor = backgroundColor;

            // Forțează actualizarea UI-ului
            Dispatcher.Dispatch(() =>
            {
                // Actualizează culorile pentru fiecare frame
                UpdateFrameColors();

                // Forțează re-desenarea
                ForceLayout();
            });
        }

        private void UpdateFrameColors()
        {
            var cardBackgroundColor = (Color)Application.Current.Resources["CardBackground"];
            var borderColor = (Color)Application.Current.Resources["BorderColor"];

            // Obține toate frame-urile din pagină
            var frames = this.FindAllChildren<Frame>();
            foreach (var frame in frames)
            {
                // Nu schimba culoarea butoanelor colorate special
                if (frame.BackgroundColor != Color.FromArgb("#FFEBEE") &&
                    frame.BackgroundColor != Color.FromArgb("#FEF2F2"))
                {
                    frame.BackgroundColor = cardBackgroundColor;
                    frame.BorderColor = borderColor;
                }
            }
        }

        private void UpdateUI()
        {
            LoadUserData(); // Reîncarcă datele utilizatorului
            UpdateThemeUI();
            UpdateCurrencyUI();
            UpdateLanguageUI();
            UpdateAutoTranslationUI();
        }

        private void UpdateThemeUI()
        {
            if (ThemeManager.CurrentTheme == AppThemeMode.Dark)
            {
                ThemeToggleButton.Text = "☀️";
                ThemeIconLabel.Text = "🌙";
                ThemeStatusLabel.Text = "Temă curentă: Întunecat";
            }
            else
            {
                ThemeToggleButton.Text = "🌓";
                ThemeIconLabel.Text = "☀️";
                ThemeStatusLabel.Text = "Temă curentă: Lumină";
            }

            // Reaplică tema pentru a actualiza culorile
            ApplyTheme();
        }

        private void UpdateCurrencyUI()
        {
            var currentCurrency = CurrencyManager.CurrentCurrency;
            var flag = CurrencyManager.GetCurrencyFlag(currentCurrency);
            var symbol = CurrencyManager.GetCurrencySymbol(currentCurrency);

            CurrencyFlagLabel.Text = flag;
            CurrencyNameLabel.Text = $"{currentCurrency} ({symbol})";
        }

        private void UpdateLanguageUI()
        {
            var currentLanguage = LocalizationManager.CurrentLanguage;
            var flag = LocalizationManager.GetFlag(currentLanguage);

            LanguageFlagLabel.Text = flag;
            LanguageNameLabel.Text = currentLanguage.ToString();
        }

        private void UpdateAutoTranslationUI()
        {
            bool isAutoTranslationEnabled = Preferences.Get(AutoTranslationKey, true);
            AutoTranslationSwitch.IsToggled = isAutoTranslationEnabled;
            AutoTranslationStatusLabel.Text = isAutoTranslationEnabled ? "Activată" : "Dezactivată";
        }

        private async void OnEditProfileClicked(object sender, EventArgs e)
        {
            var currentName = TransactionManager.UserName;
            var currentEmail = Preferences.Get(UserEmailKey, "alexandru@example.com");
			var currentAge = Preferences.Get(UserAgeKey, 0);

            // 1. Schimbă numele
            var newName = await DisplayPromptAsync(
                "Editează profil",
                "Introdu noul nume:",
                "Salvează",
                "Anulează",
                currentName,
                20);

            if (!string.IsNullOrWhiteSpace(newName) && newName != currentName)
            {
                TransactionManager.UpdateUserName(newName);
                UserNameLabel.Text = newName;
                UserInitialsLabel.Text = newName[0].ToString().ToUpper();

				var newAgeText = await DisplayPromptAsync(
					"Vârsta",
					"Introdu vârsta:",
					"Salvează",
					"Anulează",
					currentAge > 0 ? currentAge.ToString() : string.Empty,
					3,
					Keyboard.Numeric);

				if (int.TryParse(newAgeText, out var newAge) && newAge > 0)
				{
					Preferences.Set(UserAgeKey, newAge);
					UserAgeLabel.Text = $"Vârsta: {newAge}";
				}

                // 2. Schimbă email-ul
                var newEmail = await DisplayPromptAsync(
                    "Adresa de email",
                    "Introdu noua adresă de email:",
                    "Salvează",
                    "Anulează",
                    currentEmail);

                if (!string.IsNullOrWhiteSpace(newEmail) && newEmail != currentEmail)
                {
                    // Salvează noul email în Preferences
                    Preferences.Set(UserEmailKey, newEmail);
                    UserEmailLabel.Text = newEmail; // Actualizează UI-ul imediat

					var ageValue = Preferences.Get(UserAgeKey, 0);
					var ageText = ageValue > 0 ? ageValue.ToString() : "-";

                    await DisplayAlert("Succes",
                        $"Profil actualizat!\n\nNume: {newName}\nEmail: {newEmail}\nVârsta: {ageText}",
                        "OK");
                }
                else
                {
                    // Dacă nu s-a schimbat email-ul
                    await DisplayAlert("Succes",
                        $"Profil actualizat!\n\nNume: {newName}\nVârsta: {Preferences.Get(UserAgeKey, 0)}",
                        "OK");
                }

                // Salvează toate datele
                TransactionManager.AutoSave();
			MessagingCenter.Unsubscribe<SecondActivity, string>(this, IntentKeys.RESULT_STATUS);
            }
            else
            {
                // Dacă nu s-a schimbat numele, schimbă doar email-ul
                var newEmail = await DisplayPromptAsync(
                    "Adresa de email",
                    "Introdu noua adresă de email:",
                    "Salvează",
                    "Anulează",
                    currentEmail);

				var newAgeText = await DisplayPromptAsync(
					"Vârsta",
					"Introdu vârsta:",
					"Salvează",
					"Anulează",
					currentAge > 0 ? currentAge.ToString() : string.Empty,
					3,
					Keyboard.Numeric);

				if (int.TryParse(newAgeText, out var newAge) && newAge > 0)
				{
					Preferences.Set(UserAgeKey, newAge);
					UserAgeLabel.Text = $"Vârsta: {newAge}";
				}

                if (!string.IsNullOrWhiteSpace(newEmail) && newEmail != currentEmail)
                {
                    // Salvează noul email în Preferences
                    Preferences.Set(UserEmailKey, newEmail);
                    UserEmailLabel.Text = newEmail; // Actualizează UI-ul imediat

                    await DisplayAlert("Succes",
                        $"Profil actualizat!\n\nEmail: {newEmail}\nVârsta: {Preferences.Get(UserAgeKey, 0)}",
                        "OK");

                    TransactionManager.AutoSave();
                }
            }
        }

        private async void OnChangeLanguageClicked(object sender, EventArgs e)
        {
            var languages = LocalizationManager.GetAllLanguages();
            var languageOptions = languages.Select(l => $"{LocalizationManager.GetFlag(l)} {l}").ToArray();

            var selectedOption = await DisplayActionSheet(
                "Selectează limba",
                "Anulează",
                null,
                languageOptions);

            if (!string.IsNullOrEmpty(selectedOption) && selectedOption != "Anulează")
            {
                var languageName = selectedOption.Split(' ')[1];
                if (Enum.TryParse<AppLanguage>(languageName, out var selectedLanguage))
                {
                    // Schimbă limba imediat
                    LocalizationManager.CurrentLanguage = selectedLanguage;

                    // Salvează setările
                    TransactionManager.SaveAllSettings();

                    // Actualizează UI-ul
                    UpdateLanguageUI();

                    await DisplayAlert("Succes",
                        $"Limba a fost schimbată în {selectedLanguage}",
                        "OK");
                }
            }
        }

        private async void OnChangeCurrencyClicked(object sender, EventArgs e)
        {
            var currencies = CurrencyManager.GetAllCurrencies();
            var currencyOptions = currencies.Select(c => $"{c.Flag} {c.Currency} ({c.Symbol})").ToArray();

            var selectedOption = await DisplayActionSheet(
                "Selectează moneda",
                "Anulează",
                null,
                currencyOptions);

            if (!string.IsNullOrEmpty(selectedOption) && selectedOption != "Anulează")
            {
                var currencyCode = selectedOption.Split(' ')[1];
                if (Enum.TryParse<Currency>(currencyCode, out var selectedCurrency))
                {
                    CurrencyManager.CurrentCurrency = selectedCurrency;
                    TransactionManager.SaveAllSettings();

                    // Actualizează UI-ul
                    UpdateCurrencyUI();

                    await DisplayAlert("Succes",
                        $"Moneda a fost schimbată în {selectedCurrency}\n\n" +
                        $"Toate sumele vor fi afișate în {CurrencyManager.GetCurrencySymbol(selectedCurrency)}",
                        "OK");
                }
            }
        }

        private async void OnToggleThemeClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            await button.ScaleTo(0.9, 100);
            await button.ScaleTo(1, 100);

            ThemeManager.ToggleTheme();
            TransactionManager.SaveAllSettings();

            // Actualizează UI-ul - tema se va aplica automat prin OnThemeChanged
        }

        private void OnAutoTranslationToggled(object sender, ToggledEventArgs e)
        {
            Preferences.Set(AutoTranslationKey, e.Value);
            LocalizationManager.SetAutoTranslation(e.Value);
            AutoTranslationStatusLabel.Text = e.Value ? "Activată" : "Dezactivată";
        }

        private void OnThemeChanged(object sender, EventArgs e)
        {
            // Aplică tema imediat când se schimbă
            UpdateThemeUI();
            ApplyTheme();
        }

        private void OnCurrencyChanged(object sender, EventArgs e)
        {
            UpdateCurrencyUI();
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            UpdateLanguageUI();
        }

        private async void OnBackupDataClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert(
                "Backup date",
                "Dorești să creezi un backup al datelor?",
                "Da, creează backup",
                "Anulează");

            if (confirm)
            {
                TransactionManager.AutoSave();
                await DisplayAlert("Succes",
                    "Backup-ul a fost creat cu succes!",
                    "OK");
            }
        }

        private async void OnExportDataClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert(
                "Exportă date",
                "Dorești să exporti datele în format CSV?",
                "Da, exportă",
                "Anulează");

            if (confirm)
            {
                var count = TransactionManager.Transactions.Count;
                await DisplayAlert("Succes",
                    $"Export completat! {count} tranzacții au fost exportate.",
                    "OK");
            }
        }

        private async void OnImportDataClicked(object sender, EventArgs e)
        {
            var options = new[] {
                "Fișier CSV",
                "Backup JSON",
                "Import date demo",
                "Anulează"
            };

            var selected = await DisplayActionSheet(
                "Importă date",
                "Anulează",
                null,
                options);

            if (selected != null && selected != "Anulează" && selected != "Import date demo")
            {
                await DisplayAlert("Import date",
                    "Această funcție va fi disponibilă în următoarea actualizare.",
                    "OK");
            }
            else if (selected == "Import date demo")
            {
                TransactionManager.ReloadDemoData();
                await DisplayAlert("Succes",
                    "Datele demo au fost încărcate cu succes!",
                    "OK");
            }
        }

        private async void OnClearAllDataClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert("Atenție",
                "Sigur dorești să ștergi toate datele?\n\n" +
                "Această acțiune este ireversibilă!\n\n" +
                "Continuă?",
                "Da, șterge tot",
                "Anulează");

            if (confirm)
            {
                var confirm2 = await DisplayPromptAsync("Confirmare finală",
                    "Scrie 'DELETE' pentru a confima ștergerea:",
                    "Șterge",
                    "Anulează");

                if (confirm2?.ToUpper() == "DELETE")
                {
                    // Șterge email-ul din Preferences
                    Preferences.Remove(UserEmailKey);

                    TransactionManager.ResetAllData();

                    // Actualizează UI-ul cu valorile implicite
                    LoadUserData();

                    await DisplayAlert("Succes",
                        "Toate datele au fost șterse!\n\n" +
                        "Email resetat la valoarea implicită.",
                        "OK");
                }
            }
        }

        private async void OnContactSupportClicked(object sender, EventArgs e)
        {
            var currentEmail = Preferences.Get(UserEmailKey, "alexandru@example.com");

            await DisplayAlert("Suport tehnic",
                $"Contact suport:\n\n" +
                $"Email: support@moneyapp.md\n" +
                $"Telefon: +373 22 123 456\n" +
                $"Program: Luni-Vineri, 9:00-18:00\n\n" +
                $"Email-ul tău: {currentEmail}\n\n" +
                $"Vom contacta în curând!",
                "OK");
        }

        private async void OnRateAppClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert("Evaluează aplicația",
                "Îți place aplicația noastră?\n\n" +
                "Ne-ar ajuta foarte mult un review!",
                "Lasă un review",
                "Mai târziu");

            if (confirm)
            {
                await DisplayAlert("Mulțumim!",
                    $"Feedback-ul tău este important pentru noi!\n\n" +
                    $"Vom lua în considerare toate sugestiile pentru a îmbunătăți aplicația.",
                    "OK");
            }
        }

        private async void OnPrivacyPolicyClicked(object sender, EventArgs e)
        {
            var currentEmail = Preferences.Get(UserEmailKey, "alexandru@example.com");

            await DisplayAlert("Politica de confidențialitate",
                "POLITICA DE CONFIDENȚIALITATE\n\n" +
                "1. Date colectate\n" +
                "• Informații despre tranzacții\n" +
                "• Categorii și sume\n" +
                "• Date de autentificare\n" +
                $"• Email: {currentEmail}\n\n" +
                "2. Utilizarea datelor\n" +
                "• Pentru funcționalitatea aplicației\n" +
                "• Pentru statistici anonime\n" +
                "• Pentru îmbunătățirea serviciului\n\n" +
                "3. Protecția datelor\n" +
                "• Datele sunt stocate local pe dispozitiv\n" +
                "• Fără partajare cu terți\n" +
                "• Criptare a datelor sensibile",
                "OK");
        }

        private async void OnTermsClicked(object sender, EventArgs e)
        {
            var currentEmail = Preferences.Get(UserEmailKey, "alexandru@example.com");

            await DisplayAlert("Termeni și condiții",
                "TERMENI ȘI CONDIȚII DE UTILIZARE\n\n" +
                "1. Acceptarea termenilor\n" +
                "Prin utilizarea acestei aplicații, acceptați termenii și condițiile.\n\n" +
                "2. Drepturi de utilizare\n" +
                "• Utilizare personală, necomercială\n" +
                "• Interzisă distribuția aplicației\n\n" +
                "3. Limitarea răspunderii\n" +
                "• Nu garantăm exactitatea calculelor\n" +
                "• Verificați întotdeauna informațiile financiare\n\n" +
                $"4. Contact\n" +
                $"• Email asociat: {currentEmail}",
                "OK");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            var currentName = TransactionManager.UserName;
            var currentEmail = Preferences.Get(UserEmailKey, "alexandru@example.com");
			var currentAge = Preferences.Get(UserAgeKey, 0);

            var confirm = await DisplayAlert("Deconectare",
                $"Confirmi deconectarea?\n\n" +
                $"Cont curent:\n" +
                $"Nume: {currentName}\n" +
                $"Email: {currentEmail}\n" +
				$"Vârsta: {currentAge}\n\n" +
                $"Datele vor rămâne salvate pe dispozitiv.",
                "Deconectare",
                "Anulează");

            if (confirm)
            {
                // Salvează tranzacțiile
                TransactionManager.AutoSave();

                // Reset la valori implicite pentru UI
                TransactionManager.UserName = "Utilizator";

                // Șterge DOAR email-ul, nu toate preferințele
                Preferences.Remove(UserEmailKey);
				Preferences.Remove(UserAgeKey);

                // Actualizează UI-ul imediat
                LoadUserData();

                await DisplayAlert("Deconectat",
                    $"Te-ai deconectat cu succes!\n\n" +
                    $"Datele au fost salvate.\n" +
                    $"Nume: {TransactionManager.UserName}\n" +
                    $"Email: {Preferences.Get(UserEmailKey, "alexandru@example.com")}\n" +
					$"Vârsta: {Preferences.Get(UserAgeKey, 0)}",
                    "OK");
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            ThemeManager.OnThemeChanged -= OnThemeChanged;
            CurrencyManager.OnCurrencyChanged -= OnCurrencyChanged;
            LocalizationManager.OnLanguageChanged -= OnLanguageChanged;

            TransactionManager.AutoSave();
        }

        // Metodă helper pentru a găsi toate elementele de un anumit tip
        private List<T> FindAllChildren<T>() where T : VisualElement
        {
            var results = new List<T>();
            FindChildren(this, results);
            return results;
        }

        private void FindChildren<T>(VisualElement parent, List<T> results) where T : VisualElement
        {
            if (parent is T typedParent)
            {
                results.Add(typedParent);
            }

            if (parent is Layout layout)
            {
                foreach (var child in layout.Children)
                {
                    if (child is VisualElement visualChild)
                    {
                        FindChildren(visualChild, results);
                    }
                }
            }
            else if (parent is ContentView contentView && contentView.Content is VisualElement content)
            {
                FindChildren(content, results);
            }
            else if (parent is Frame frame && frame.Content is VisualElement frameContent)
            {
                FindChildren(frameContent, results);
            }
        }
    }
}