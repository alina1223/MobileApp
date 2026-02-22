using System.Globalization;
using Microsoft.Maui.Storage;

namespace MoneyAppSimple
{
    public enum AppLanguage
    {
        Română,
        English,
        Русский,
        Français,
        Español,
        Deutsch
    }

    public static class LocalizationManager
    {
        private const string LanguageKey = "AppLanguage";
        private static AppLanguage _currentLanguage = AppLanguage.Română;
        private static bool _isInitialized = false;
        public static event EventHandler OnLanguageChanged;

        // Кэш автоматических переводов
        private static readonly Dictionary<string, Dictionary<string, string>> _autoTranslations = new();
        private static bool _useAutoTranslation = true;

        public static AppLanguage CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    Preferences.Set(LanguageKey, value.ToString());

                    // Немедленное обновление культуры
                    var culture = GetCultureInfo(value);
                    CultureInfo.CurrentCulture = culture;
                    CultureInfo.CurrentUICulture = culture;

                    // Инициализация сервиса перевода
                    TranslationService.Initialize();

                    // Триггер для перезагрузки всех текстов
                    OnLanguageChanged?.Invoke(null, EventArgs.Empty);
                }
            }
        }

        private static readonly Dictionary<AppLanguage, Dictionary<string, string>> _translations = new()
        {
            {
                AppLanguage.Română, new Dictionary<string, string>
                {
                    {"Welcome", "Bună ziua, 👋"},
                    {"TotalBalance", "Balanța totală"},
                    {"Income", "Venituri"},
                    {"Expenses", "Cheltuieli"},
                    {"QuickActions", "Acțiuni rapide"},
                    {"Add", "Adaugă"},
                    {"Transactions", "Tranzacții"},
                    {"Goals", "Obiective"},
                    {"Theme", "Temă"},
                    {"DarkTheme", "Întunecat"},
                    {"LightTheme", "Lumină"},
                    {"RecentTransactions", "Tranzacții recente"},
                    {"Last5Transactions", "Ultimele 5 tranzacții"},
                    {"ViewAll", "Vezi toate"},
                    {"Home", "Acasă"},
                    {"TransactionsTab", "Tranzacții"},
                    {"GoalsTab", "Obiective"},
                    {"Statistics", "Statistici"},
                    {"Settings", "Setări"},
                    {"AllTransactions", "Toate tranzacțiile"},
                    {"TotalTransactions", "tranzacții în total"},
                    {"NoTransactions", "Nu există tranzacții"},
                    {"AddFirstTransaction", "Adaugă prima ta tranzacție!"},
                    {"Search", "Caută"},
                    {"Filter", "Filtrează"},
                    {"AddIncome", "Adaugă Venit"},
                    {"AddExpense", "Adaugă Cheltuială"},
                    {"TransactionDetails", "Completează detaliile tranzacției"},
                    {"Description", "Descriere"},
                    {"DescriptionPlaceholder", "Ex: Salariu Decembrie"},
                    {"Amount", "Sumă"},
                    {"AmountReceived", "Suma primită"},
                    {"AmountSpent", "Suma cheltuită"},
                    {"Category", "Categorie"},
                    {"SelectCategory", "Selectează categoria"},
                    {"Date", "Dată"},
                    {"SaveTransaction", "💾 Salvează Tranzacția"},
                    {"Cancel", "Anulează"},
                    {"TransactionSuccess", "Tranzacția a fost adăugată!"},
                    {"Salary", "Salariu"},
                    {"Freelance", "Freelance"},
                    {"Investments", "Investiții"},
                    {"Bonus", "Bonus"},
                    {"Gift", "Cadou"},
                    {"Other", "Altele"},
                    {"Food", "Mâncare"},
                    {"Transport", "Transport"},
                    {"Entertainment", "Divertisment"},
                    {"Utilities", "Utilități"},
                    {"Health", "Sănătate"},
                    {"Shopping", "Cumpărături"}
                }
            }
        };

        // METODE NOI ADAUGATE
        public static void Initialize()
        {
            if (_isInitialized) return;

            // Загрузка сохраненного языка
            var savedLanguage = Preferences.Get(LanguageKey, AppLanguage.Română.ToString());

            if (Enum.TryParse<AppLanguage>(savedLanguage, out var language))
            {
                _currentLanguage = language;
            }

            // Инициализация сервиса перевода
            TranslationService.Initialize();

            // Установка культуры
            var culture = GetCultureInfo(_currentLanguage);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            _isInitialized = true;
        }

        public static void LoadAutoTranslations()
        {
            try
            {
                string json = Preferences.Get("AutoTranslations", string.Empty);
                if (!string.IsNullOrEmpty(json))
                {
                    var loaded = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json);
                    if (loaded != null)
                    {
                        _autoTranslations.Clear();
                        foreach (var kvp in loaded)
                        {
                            _autoTranslations[kvp.Key] = kvp.Value;
                        }
                    }
                }

                // Загрузка настройки для автоматического перевода
                _useAutoTranslation = Preferences.Get("UseAutoTranslation", true);
            }
            catch
            {
                // Игнорирование ошибок
            }
        }

        public static void SaveAutoTranslations()
        {
            try
            {
                string json = System.Text.Json.JsonSerializer.Serialize(_autoTranslations);
                Preferences.Set("AutoTranslations", json);
            }
            catch
            {
                
            }
        }
        

        public static string GetTranslation(string key)
        {
          
            if (!_isInitialized)
            {
                Initialize();
            }

            
            if (_currentLanguage == AppLanguage.Română)
            {
                if (_translations[AppLanguage.Română].TryGetValue(key, out var romanianValue))
                {
                    return romanianValue;
                }
                return key;
            }

           
            if (_useAutoTranslation && _autoTranslations.TryGetValue(_currentLanguage.ToString(), out var autoDict) &&
                autoDict.TryGetValue(key, out var autoValue))
            {
                return autoValue;
            }

           
            if (_useAutoTranslation)
            {
                try
                {
                    
                    if (_translations[AppLanguage.Română].TryGetValue(key, out var sourceText))
                    {
                        
                        var translated = TranslateAutoAsync(sourceText, _currentLanguage).Result;

                        
                        if (!_autoTranslations.ContainsKey(_currentLanguage.ToString()))
                        {
                            _autoTranslations[_currentLanguage.ToString()] = new Dictionary<string, string>();
                        }
                        _autoTranslations[_currentLanguage.ToString()][key] = translated;

                        return translated;
                    }
                }
                catch
                {
                   
                }
            }

           
            if (_translations[AppLanguage.Română].TryGetValue(key, out var romanianValueFallback))
            {
                return romanianValueFallback;
            }

            
            return key;
        }

       
        private static async Task<string> TranslateAutoAsync(string text, AppLanguage targetLanguage)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            // Инициализация сервиса перевода
            TranslationService.Initialize();

            // Получение кода целевого языка
            string targetLangCode = targetLanguage switch
            {
                AppLanguage.English => "en",
                AppLanguage.Русский => "ru",
                AppLanguage.Français => "fr",
                AppLanguage.Español => "es",
                AppLanguage.Deutsch => "de",
                _ => "en"
            };

            // Использование сервиса перевода
            return await TranslationService.TranslateAsync(text, targetLangCode, "ro");
        }

        public static void SetLanguage(AppLanguage language)
        {
            CurrentLanguage = language;
        }

        public static AppLanguage GetCurrentLanguage()
        {
            return _currentLanguage;
        }

        private static CultureInfo GetCultureInfo(AppLanguage language)
        {
            return language switch
            {
                AppLanguage.Română => new CultureInfo("ro-RO"),
                AppLanguage.English => new CultureInfo("en-US"),
                AppLanguage.Русский => new CultureInfo("ru-RU"),
                AppLanguage.Français => new CultureInfo("fr-FR"),
                AppLanguage.Español => new CultureInfo("es-ES"),
                AppLanguage.Deutsch => new CultureInfo("de-DE"),
                _ => new CultureInfo("ro-RO")
            };
        }

        public static string[] GetLanguageNames()
        {
            return Enum.GetNames(typeof(AppLanguage));
        }

        public static List<AppLanguage> GetAllLanguages()
        {
            return Enum.GetValues(typeof(AppLanguage)).Cast<AppLanguage>().ToList();
        }

        public static string GetFlag(AppLanguage language)
        {
            return language switch
            {
                AppLanguage.Română => "🇷🇴",
                AppLanguage.English => "🇺🇸",
                AppLanguage.Русский => "🇷🇺",
                AppLanguage.Français => "🇫🇷",
                AppLanguage.Español => "🇪🇸",
                AppLanguage.Deutsch => "🇩🇪",
                _ => "🇷🇴"
            };
        }

        /// <summary>
        /// Включение или отключение автоматического перевода
        /// </summary>
        public static void SetAutoTranslation(bool enabled)
        {
            _useAutoTranslation = enabled;
            Preferences.Set("UseAutoTranslation", enabled);
        }
    }
}