using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Maui.Storage;

namespace MoneyAppSimple
{
    public enum Currency
    {
        MDL,
        EUR,
        USD,
        RON,
        UAH,
        GBP,
        RUB,
        CHF
    }

    public class CurrencyExchangeRate
    {
        public Currency Currency { get; set; } // Schimbă înapoi la Currency (nu CurrencyCode)
        public string Symbol { get; set; }
        public string Flag { get; set; }
        public decimal RateToMDL { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class CurrencyRateResponse
    {
        [JsonPropertyName("rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }

    public static class CurrencyManager
    {
        private const string CurrencyKey = "AppCurrency";
        private static Currency _currentCurrency = Currency.MDL;
        private static Dictionary<Currency, CurrencyExchangeRate> _exchangeRates = new();
        private static readonly HttpClient _httpClient = new();
        private static bool _isUpdating = false;
        private static bool _isInitialized = false;

        public static Currency CurrentCurrency
        {
            get => _currentCurrency;
            set
            {
                if (_currentCurrency != value)
                {
                    _currentCurrency = value;
                    Preferences.Set(CurrencyKey, value.ToString());
                    OnCurrencyChanged?.Invoke(null, EventArgs.Empty);
                }
            }
        }

        public static event EventHandler OnCurrencyChanged;

        public static void Initialize()
        {
            if (_isInitialized) return;

            // Загрузка сохраненной валюты
            var savedCurrency = Preferences.Get(CurrencyKey, Currency.MDL.ToString());
            if (Enum.TryParse<Currency>(savedCurrency, out var currency))
            {
                _currentCurrency = currency;
            }

            // Инициализация курсов обмена
            InitializeExchangeRates();

            // Начало обновления курсов в фоне
            _ = Task.Run(async () => await UpdateExchangeRatesAsync());

            _isInitialized = true;
        }

        private static void InitializeExchangeRates()
        {
            _exchangeRates = new Dictionary<Currency, CurrencyExchangeRate>
            {
                [Currency.MDL] = new CurrencyExchangeRate { Currency = Currency.MDL, Symbol = "MDL", Flag = "🇲🇩", RateToMDL = 1, LastUpdated = DateTime.Now },
                [Currency.EUR] = new CurrencyExchangeRate { Currency = Currency.EUR, Symbol = "€", Flag = "🇪🇺", RateToMDL = 19.5m, LastUpdated = DateTime.Now },
                [Currency.USD] = new CurrencyExchangeRate { Currency = Currency.USD, Symbol = "$", Flag = "🇺🇸", RateToMDL = 18.0m, LastUpdated = DateTime.Now },
                [Currency.RON] = new CurrencyExchangeRate { Currency = Currency.RON, Symbol = "lei", Flag = "🇷🇴", RateToMDL = 3.9m, LastUpdated = DateTime.Now },
                [Currency.UAH] = new CurrencyExchangeRate { Currency = Currency.UAH, Symbol = "₴", Flag = "🇺🇦", RateToMDL = 0.45m, LastUpdated = DateTime.Now },
                [Currency.GBP] = new CurrencyExchangeRate { Currency = Currency.GBP, Symbol = "£", Flag = "🇬🇧", RateToMDL = 22.5m, LastUpdated = DateTime.Now },
                [Currency.RUB] = new CurrencyExchangeRate { Currency = Currency.RUB, Symbol = "₽", Flag = "🇷🇺", RateToMDL = 0.18m, LastUpdated = DateTime.Now },
                [Currency.CHF] = new CurrencyExchangeRate { Currency = Currency.CHF, Symbol = "CHF", Flag = "🇨🇭", RateToMDL = 20.2m, LastUpdated = DateTime.Now }
            };
        }

        public static async Task UpdateExchangeRatesAsync()
        {
            if (_isUpdating) return;

            _isUpdating = true;
            try
            {
                // Использование бесплатного API для курсов обмена
                var response = await _httpClient.GetAsync("https://api.exchangerate-api.com/v4/latest/USD");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<CurrencyRateResponse>();

                    if (data?.Rates != null)
                    {
                        // Курс USD к MDL (базовый)
                        var usdToMdl = data.Rates.ContainsKey("MDL") ? data.Rates["MDL"] : 18.0m;

                        // Обновление всех курсов на основе USD
                        UpdateRate(Currency.EUR, "EUR", usdToMdl, data.Rates);
                        UpdateRate(Currency.GBP, "GBP", usdToMdl, data.Rates);
                        UpdateRate(Currency.CHF, "CHF", usdToMdl, data.Rates);
                        UpdateRate(Currency.RON, "RON", usdToMdl, data.Rates);
                        UpdateRate(Currency.UAH, "UAH", usdToMdl, data.Rates);
                        UpdateRate(Currency.RUB, "RUB", usdToMdl, data.Rates);

                        // Курс USD
                        _exchangeRates[Currency.USD].RateToMDL = usdToMdl;

                        // Обновление timestamp
                        foreach (var rate in _exchangeRates.Values)
                        {
                            rate.LastUpdated = DateTime.Now;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to fetch exchange rates: {ex.Message}");
                // Использование локальных курсов
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private static void UpdateRate(Currency currency, string currencyCode, decimal usdToMdl, Dictionary<string, decimal> rates)
        {
            if (rates.ContainsKey(currencyCode) && rates[currencyCode] > 0)
            {
                _exchangeRates[currency].RateToMDL = usdToMdl / rates[currencyCode];
            }
        }

        // МЕТОДЫ КОНВЕРСИИ

        public static decimal Convert(decimal amount, Currency fromCurrency, Currency toCurrency)
        {
            if (fromCurrency == toCurrency) return amount;

            // Конвертация в MDL сначала
            var amountInMDL = ConvertToMDL(amount, fromCurrency);

            // Затем конвертация из MDL в нужную валюту
            return ConvertFromMDL(amountInMDL, toCurrency);
        }

        public static decimal ConvertFromMDL(decimal amountInMDL, Currency toCurrency)
        {
            if (_exchangeRates.TryGetValue(toCurrency, out var rate))
            {
                return amountInMDL / rate.RateToMDL;
            }
            return amountInMDL; // Fallback
        }

        public static decimal ConvertToMDL(decimal amount, Currency fromCurrency)
        {
            if (_exchangeRates.TryGetValue(fromCurrency, out var rate))
            {
                return amount * rate.RateToMDL;
            }
            return amount; // Fallback
        }

        // ФОРМАТИРОВАНИЕ

        public static string FormatCurrency(decimal amount)
        {
            if (_exchangeRates.TryGetValue(CurrentCurrency, out var rate))
            {
                var convertedAmount = ConvertFromMDL(amount, CurrentCurrency);
                return $"{convertedAmount:N2} {rate.Symbol}";
            }
            return $"{amount:N2} MDL";
        }

        public static string FormatCurrency(decimal amount, Currency currency)
        {
            if (_exchangeRates.TryGetValue(currency, out var rate))
            {
                var convertedAmount = ConvertFromMDL(amount, currency);
                return $"{convertedAmount:N2} {rate.Symbol}";
            }
            return $"{amount:N2} MDL";
        }

        // УТИЛИТАРНЫЕ МЕТОДЫ

        public static List<CurrencyExchangeRate> GetAllCurrencies()
        {
            return _exchangeRates.Values.OrderBy(x => x.Currency.ToString()).ToList();
        }

        public static string GetCurrencySymbol(Currency currency)
        {
            return _exchangeRates.TryGetValue(currency, out var rate) ? rate.Symbol : "MDL";
        }

        public static string GetCurrencyFlag(Currency currency)
        {
            return _exchangeRates.TryGetValue(currency, out var rate) ? rate.Flag : "🇲🇩";
        }

        public static CurrencyExchangeRate GetExchangeRate(Currency currency)
        {
            return _exchangeRates.TryGetValue(currency, out var rate) ? rate : _exchangeRates[Currency.MDL];
        }
    }
}