using Microsoft.Maui.Controls;

namespace MoneyAppSimple
{
    /// <summary>
    /// SecondActivity - Activitate secundară pentru laborator
    /// Primește date prin Intent Explicit (putExtra) și returnează rezultat (setResult)
    /// Implementează Implicit Intents pentru Web, Maps și Share
    /// </summary>
    public partial class SecondActivity : ContentPage
    {
        private const string UserAgeKey = "UserAge";
        private bool _isSyncing;
        private string _userMessage;
        private int _userAge;
        private string _priority;

        public SecondActivity(string message, int age, string priority)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("📱 SecondActivity - Constructor apelat");
            Console.WriteLine("📥 Date primite prin putExtra():");
            Console.WriteLine($"   {IntentKeys.EXTRA_USER_MESSAGE}: {message}");
            Console.WriteLine($"   {IntentKeys.EXTRA_USER_AGE}: {age}");
            Console.WriteLine($"   {IntentKeys.EXTRA_PRIORITY}: {priority}");
            Console.WriteLine("==================================");

            _userMessage = message;
            _userAge = age;
            _priority = priority;

            InitializeComponent();
			PriorityPicker.ItemsSource = PriorityLevelExtensions.GetAllPriorityLevels();
			PriorityPicker.SelectedIndex = 0;

            DisplayReceivedData();
            ApplyTheme();
        }

        public SecondActivity()
        {
            InitializeComponent();
			PriorityPicker.ItemsSource = PriorityLevelExtensions.GetAllPriorityLevels();
			PriorityPicker.SelectedIndex = 0;
			_userMessage = string.Empty;
			_userAge = Preferences.Get(UserAgeKey, 0);
			_priority = string.Empty;
			DisplayReceivedData();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            Console.WriteLine("==================================");
            Console.WriteLine("📱 SecondActivity - OnAppearing (onResume/onStart)");
            Console.WriteLine("⏰ Timp: " + DateTime.Now.ToString("HH:mm:ss"));
            Console.WriteLine("==================================");

            ApplyTheme();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            Console.WriteLine("==================================");
            Console.WriteLine("😴 SecondActivity - OnDisappearing (onPause/onStop)");
            Console.WriteLine("⏰ Timp: " + DateTime.Now.ToString("HH:mm:ss"));
            Console.WriteLine("==================================");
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

        private void DisplayReceivedData()
        {
            _isSyncing = true;
            try
            {
				MessageEntry.Text = _userMessage;

				var age = _userAge > 0 ? _userAge : Preferences.Get(UserAgeKey, 0);
				AgeEntry.Text = age > 0 ? age.ToString() : string.Empty;

				if (!string.IsNullOrWhiteSpace(_priority))
					PriorityPicker.SelectedItem = _priority;
				else
					_priority = PriorityPicker.SelectedItem?.ToString() ?? string.Empty;
            }
            finally
            {
                _isSyncing = false;
            }

            Console.WriteLine("✅ Date afișate în UI");
        }

		private void OnMessageChanged(object sender, TextChangedEventArgs e)
		{
			if (_isSyncing)
				return;

			_userMessage = e.NewTextValue ?? string.Empty;
		}

		private void OnAgeChanged(object sender, TextChangedEventArgs e)
		{
			if (_isSyncing)
				return;

			if (!int.TryParse(e.NewTextValue, out var age) || age < 0)
				return;

			_userAge = age;
			Preferences.Set(UserAgeKey, age);
		}

		private void OnPriorityChanged(object sender, EventArgs e)
		{
			if (_isSyncing)
				return;

			_priority = PriorityPicker.SelectedItem?.ToString() ?? string.Empty;
		}

        // ==================== PARTEA E: IMPLICIT INTENTS ====================

        /// <summary>
        /// Intent Implicit 1: Deschide browser web
        /// Android: Intent.ACTION_VIEW + Uri("https://www.ceiti.md")
        /// </summary>
        private async void OnOpenWebsite(object sender, EventArgs e)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("🌐 INTENT IMPLICIT: ACTION_VIEW (Web Browser)");
            Console.WriteLine($"   URI: {IntentKeys.URI_CEITI_WEB}");
            Console.WriteLine("==================================");

            try
            {
                // Animație buton
                var button = (Button)sender;
                await button.ScaleTo(0.95, 100);
                await button.ScaleTo(1, 100);

                // Deschide browser (echivalent cu Intent.ACTION_VIEW în Android)
                await Launcher.OpenAsync(new Uri(IntentKeys.URI_CEITI_WEB));

                Console.WriteLine("✅ Browser deschis cu succes");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la deschidere browser: {ex.Message}");
                await DisplayAlert("Eroare", 
                    "Nu s-a putut deschide browser-ul!", 
                    "OK");
            }
        }

        /// <summary>
        /// Intent Implicit 2: Deschide aplicația de hărți
        /// Android: Intent.ACTION_VIEW + Uri("geo:47.0163,28.8052?q=CEITI")
        /// </summary>
        private async void OnOpenMaps(object sender, EventArgs e)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("📍 INTENT IMPLICIT: ACTION_VIEW (Maps)");
            Console.WriteLine($"   URI: {IntentKeys.URI_CEITI_LOCATION}");
            Console.WriteLine("   Coordonate: 47.0163, 28.8052 (Chișinău, CEITI)");
            Console.WriteLine("==================================");

            try
            {
                // Animație buton
                var button = (Button)sender;
                await button.ScaleTo(0.95, 100);
                await button.ScaleTo(1, 100);

                // Deschide în Google Maps (browser) ca să evităm Bing Maps pe Windows
				var lat = 47.0163;
				var lon = 28.8052;
				var query = Uri.EscapeDataString("CEITI");
				var googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={lat},{lon}({query})";
				await Launcher.OpenAsync(googleMapsUrl);

                Console.WriteLine("✅ Aplicație hărți deschisă cu succes");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la deschidere hărți: {ex.Message}");
                
                // Fallback: încearcă să deschizi în browser
                try
                {
                    await Launcher.OpenAsync(new Uri(IntentKeys.URI_CEITI_LOCATION));
                }
                catch
                {
                    await DisplayAlert("Eroare", 
                        "Nu s-a putut deschide aplicația de hărți!", 
                        "OK");
                }
            }
        }

        /// <summary>
        /// Intent Implicit 3: Partajare text
        /// Android: Intent.ACTION_SEND + setType("text/plain") + EXTRA_TEXT
        /// </summary>
        private async void OnShareText(object sender, EventArgs e)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("📤 INTENT IMPLICIT: ACTION_SEND (Share)");
            Console.WriteLine("   MIME Type: text/plain");
            Console.WriteLine($"   Text: Mesajul meu din aplicație");
            Console.WriteLine("==================================");

            try
            {
                // Animație buton
                var button = (Button)sender;
                await button.ScaleTo(0.95, 100);
                await button.ScaleTo(1, 100);

                // Creează textul de partajat (include datele primite)
                string shareText = $"Laborator - Date transmise:\n\n" +
                                   $"Mesaj: {_userMessage}\n" +
                                   $"Vârsta: {_userAge} ani\n" +
                                   $"Prioritate: {_priority}\n\n" +
                                   $"Trimis din aplicația MoneyApp";

                // Partajare text (echivalent cu Intent.ACTION_SEND în Android)
                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Text = shareText,
                    Title = "Partajează date din laborator"
                });

                Console.WriteLine("✅ Dialog de partajare deschis cu succes");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la partajare: {ex.Message}");
                await DisplayAlert("Eroare", 
                    "Nu s-a putut partaja textul!", 
                    "OK");
            }
        }

        // ==================== PARTEA D: RETURNARE REZULTAT ====================

        /// <summary>
        /// Returnează rezultat către MainActivity (setResult + finish)
        /// Android: setResult(RESULT_OK, intent); finish();
        /// </summary>
        private async void OnReturnResult(object sender, EventArgs e)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("✅ RETURNARE REZULTAT către MainActivity");
            Console.WriteLine("   Echivalent cu: setResult(RESULT_OK, intent)");
            Console.WriteLine($"   Status: {IntentKeys.RESULT_SUCCESS_MESSAGE}");
            Console.WriteLine("==================================");

            try
            {
                // Animație buton
                var button = (Button)sender;
                await button.ScaleTo(0.95, 100);
                await button.ScaleTo(1, 100);

                // Creează statusul de returnare
                var age = _userAge > 0 ? _userAge : Preferences.Get(UserAgeKey, 0);
                string resultStatus = $"{IntentKeys.RESULT_SUCCESS_MESSAGE}\n\n" +
                                      $"Mesaj procesat: {_userMessage}\n" +
                                      $"Vârsta procesată: {age} ani\n" +
                                      $"Prioritate: {_priority}";

                // Trimite rezultatul înapoi către MainActivity (echivalent cu setResult)
                MessagingCenter.Send(this, IntentKeys.RESULT_STATUS, resultStatus);

                Console.WriteLine("📤 Rezultat trimis prin MessagingCenter");

                // Afișează confirmare
                await DisplayAlert("Succes", 
                    "Datele au fost procesate cu succes!\n\nÎnapoi la MainActivity...", 
                    "OK");

                // Închide activitatea (echivalent cu finish() în Android)
                await Navigation.PopAsync();

                Console.WriteLine("🔙 SecondActivity închisă (finish)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la returnare rezultat: {ex.Message}");
                await DisplayAlert("Eroare", 
                    "Eroare la procesarea rezultatului!", 
                    "OK");
            }
        }
    }
}