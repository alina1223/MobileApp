using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text;
using Microsoft.Maui.Storage;

namespace MoneyAppSimple
{
	public static class TranslationService
	{
		private static readonly HttpClient _httpClient = new HttpClient();
		private static readonly Dictionary<string, string> _translationCache = new Dictionary<string, string>();
		private static bool _isInitialized = false;

		// API-uri gratuite pentru traducere
		private static readonly List<string> _freeApis = new List<string>
		{
			"https://api.mymemory.translated.net/get", // 1000 cereri/zi gratuit
            "https://libretranslate.de/translate", // Fără limită, dar poate fi lent
            "https://translate.googleapis.com/translate_a/single" // Google (neoficial)
        };

		// Chei API (dacă vrei să folosești versiunea premium)
		private const string MyMemoryApiKey = "YOUR_API_KEY_HERE"; // Obține gratuit de la mymemory.translated.net
		private const string LibreTranslateApiKey = ""; // Opțional pentru libretranslate

		/// <summary>
		/// Inițializează serviciul de traducere
		/// </summary>
		public static void Initialize()
		{
			if (_isInitialized) return;

			// Setează timeout pentru conexiuni
			_httpClient.Timeout = TimeSpan.FromSeconds(10);

			// Încarcă cache-ul salvat
			LoadCache();

			_isInitialized = true;
		}

		/// <summary>
		/// Traduce textul în limba dorită
		/// </summary>
		public static async Task<string> TranslateAsync(string text, string targetLanguage, string sourceLanguage = "auto")
		{
			if (string.IsNullOrWhiteSpace(text))
				return text;

			try
			{
				// Creează o cheie unică pentru cache
				string cacheKey = $"{sourceLanguage}|{targetLanguage}|{text}";

				// Verifică dacă există în cache
				if (_translationCache.TryGetValue(cacheKey, out string cachedTranslation))
				{
					return cachedTranslation;
				}

				// Verifică dacă textul este deja în limba dorită
				if (IsAlreadyInTargetLanguage(text, targetLanguage))
				{
					_translationCache[cacheKey] = text;
					SaveCache();
					return text;
				}

				// Încearcă fiecare API până când reușește
				string translation = text;

				// Încearcă cu MyMemory API (primul, cel mai bun)
				translation = await TryTranslateWithMyMemory(text, targetLanguage, sourceLanguage);
				if (translation != text)
				{
					_translationCache[cacheKey] = translation;
					SaveCache();
					return translation;
				}

				// Dacă MyMemory eșuează, încearcă LibreTranslate
				translation = await TryTranslateWithLibreTranslate(text, targetLanguage, sourceLanguage);
				if (translation != text)
				{
					_translationCache[cacheKey] = translation;
					SaveCache();
					return translation;
				}

				// Dacă ambele eșuează, returnează textul original
				return text;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Eroare la traducere: {ex.Message}");
				return text; // Fallback la textul original
			}
		}

		/// <summary>
		/// Traduce textul în limba curentă a aplicației
		/// </summary>
		public static async Task<string> TranslateToCurrentLanguageAsync(string text)
		{
			string targetLanguage = GetLanguageCode(LocalizationManager.CurrentLanguage);
			return await TranslateAsync(text, targetLanguage);
		}

		/// <summary>
		/// Traduce toate textele dintr-un dicționar
		/// </summary>
		public static async Task<Dictionary<string, string>> TranslateDictionaryAsync(
			Dictionary<string, string> dictionary,
			string targetLanguage)
		{
			var result = new Dictionary<string, string>();

			foreach (var kvp in dictionary)
			{
				string translatedValue = await TranslateAsync(kvp.Value, targetLanguage);
				result[kvp.Key] = translatedValue;
			}

			return result;
		}

		/// <summary>
		/// Încearcă traducerea cu MyMemory API
		/// </summary>
		private static async Task<string> TryTranslateWithMyMemory(string text, string targetLanguage, string sourceLanguage)
		{
			try
			{
				string encodedText = Uri.EscapeDataString(text);
				string apiUrl = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={sourceLanguage}|{targetLanguage}";

				// Adaugă cheia API dacă ai una
				if (!string.IsNullOrEmpty(MyMemoryApiKey) && MyMemoryApiKey != "YOUR_API_KEY_HERE")
				{
					apiUrl += $"&key={MyMemoryApiKey}";
				}

				var response = await _httpClient.GetAsync(apiUrl);

				if (response.IsSuccessStatusCode)
				{
					var json = await response.Content.ReadAsStringAsync();
					var result = JsonSerializer.Deserialize<MyMemoryResponse>(json);

					if (result?.ResponseData?.TranslatedText != null)
					{
						return result.ResponseData.TranslatedText;
					}
				}
			}
			catch
			{
				// Ignoră erorile și returnează textul original
			}

			return text;
		}

		/// <summary>
		/// Încearcă traducerea cu LibreTranslate API
		/// </summary>
		private static async Task<string> TryTranslateWithLibreTranslate(string text, string targetLanguage, string sourceLanguage)
		{
			try
			{
				var requestData = new
				{
					q = text,
					source = sourceLanguage,
					target = targetLanguage,
					format = "text",
					api_key = LibreTranslateApiKey
				};

				string jsonRequest = JsonSerializer.Serialize(requestData);
				var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

				var response = await _httpClient.PostAsync("https://libretranslate.de/translate", content);

				if (response.IsSuccessStatusCode)
				{
					var json = await response.Content.ReadAsStringAsync();
					var result = JsonSerializer.Deserialize<LibreTranslateResponse>(json);

					if (result?.TranslatedText != null)
					{
						return result.TranslatedText;
					}
				}
			}
			catch
			{
				// Ignoră erorile și returnează textul original
			}

			return text;
		}

		/// <summary>
		/// Verifică dacă textul este deja în limba dorită
		/// </summary>
		private static bool IsAlreadyInTargetLanguage(string text, string targetLanguage)
		{
			// Simplificare: verifică dacă limba curentă este aceeași cu limba țintă
			var currentLangCode = GetLanguageCode(LocalizationManager.CurrentLanguage);
			return currentLangCode == targetLanguage;
		}

		/// <summary>
		/// Obține codul de limbă ISO 639-1
		/// </summary>
		private static string GetLanguageCode(AppLanguage language)
		{
			return language switch
			{
				AppLanguage.Română => "ro",
				AppLanguage.English => "en",
				AppLanguage.Русский => "ru",
				AppLanguage.Français => "fr",
				AppLanguage.Español => "es",
				AppLanguage.Deutsch => "de",
				_ => "en"
			};
		}

		/// <summary>
		/// Obține codul de limbă pentru un string
		/// </summary>
		public static string GetLanguageCode(string languageName)
		{
			return languageName?.ToLower() switch
			{
				"română" or "romana" or "ro" => "ro",
				"english" or "engleza" or "en" => "en",
				"русский" or "russian" or "ru" => "ru",
				"français" or "franceza" or "fr" => "fr",
				"español" or "spaniola" or "es" => "es",
				"deutsch" or "germana" or "de" => "de",
				_ => "en"
			};
		}

		/// <summary>
		/// Salvează cache-ul de traduceri
		/// </summary>
		private static void SaveCache()
		{
			try
			{
				string cacheJson = JsonSerializer.Serialize(_translationCache);
				Preferences.Set("TranslationCache", cacheJson);
			}
			catch
			{
				// Ignoră erorile la salvare
			}
		}

		/// <summary>
		/// Încarcă cache-ul de traduceri
		/// </summary>
		private static void LoadCache()
		{
			try
			{
				string cacheJson = Preferences.Get("TranslationCache", string.Empty);
				if (!string.IsNullOrEmpty(cacheJson))
				{
					var cache = JsonSerializer.Deserialize<Dictionary<string, string>>(cacheJson);
					if (cache != null)
					{
						_translationCache.Clear();
						foreach (var kvp in cache)
						{
							_translationCache[kvp.Key] = kvp.Value;
						}
					}
				}
			}
			catch
			{
				// Ignoră erorile la încărcare
			}
		}

		/// <summary>
		/// Șterge cache-ul de traduceri
		/// </summary>
		public static void ClearCache()
		{
			_translationCache.Clear();
			Preferences.Remove("TranslationCache");
		}

		/// <summary>
		/// Obține statistici despre cache
		/// </summary>
		public static string GetCacheStats()
		{
			return $"Traduceri în cache: {_translationCache.Count}";
		}

		/// <summary>
		/// Modele pentru răspunsurile API
		/// </summary>
		private class MyMemoryResponse
		{
			public ResponseData ResponseData { get; set; }
		}

		private class ResponseData
		{
			public string TranslatedText { get; set; }
		}

		private class LibreTranslateResponse
		{
			public string TranslatedText { get; set; }
		}
	}
}