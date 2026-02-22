using Microsoft.Maui;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MoneyAppSimple
{
    public enum AppThemeMode
    {
        Light,
        Dark
    }

    public static class ThemeManager
    {
        private const string ThemeKey = "AppTheme";
        private static AppThemeMode _currentTheme = AppThemeMode.Light;
        private static bool _isInitialized = false;

        public static AppThemeMode CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    ApplyTheme(value);
                    OnThemeChanged?.Invoke(null, EventArgs.Empty);
                    OnResourcesChanged?.Invoke(null, EventArgs.Empty);

                    // Сохранение предпочтений
                    Preferences.Set(ThemeKey, value.ToString());

                    // Сохранение в TransactionManager для согласованности
                    TransactionManager.SaveAllSettings();
                }
            }
        }

        static ThemeManager()
        {
            // Загрузка сохраненной темы
            var savedTheme = Preferences.Get(ThemeKey, AppThemeMode.Light.ToString());
            if (Enum.TryParse<AppThemeMode>(savedTheme, out var theme))
            {
                _currentTheme = theme;
            }
        }

        public static event EventHandler OnThemeChanged;
        public static event EventHandler OnResourcesChanged;

        public static void Initialize()
        {
            if (_isInitialized) return;
            ApplyTheme(CurrentTheme);
            _isInitialized = true;
        }

        public static void ApplyTheme(AppThemeMode theme)
        {
            var app = Application.Current;
            if (app == null) return;

           
            app.UserAppTheme = theme == AppThemeMode.Dark
                ? Microsoft.Maui.ApplicationModel.AppTheme.Dark
                : Microsoft.Maui.ApplicationModel.AppTheme.Light;

            UpdateDynamicResources(theme);
        }

        private static void UpdateDynamicResources(AppThemeMode theme)
        {
            var resources = Application.Current?.Resources;
            if (resources == null) return;

            if (theme == AppThemeMode.Dark)
            {
                resources["BackgroundColor"] = Color.FromArgb("#0F172A");
                resources["CardBackground"] = Color.FromArgb("#1E293B");
                resources["PrimaryText"] = Color.FromArgb("#F1F5F9");
                resources["SecondaryText"] = Color.FromArgb("#94A3B8");
                resources["BorderColor"] = Color.FromArgb("#334155");
                resources["PrimaryColor"] = Color.FromArgb("#6366F1");
                resources["HeaderBackground"] = Color.FromArgb("#1E293B");
                resources["HeaderText"] = Colors.White;
                resources["SuccessColor"] = Color.FromArgb("#10B981");
                resources["DangerColor"] = Color.FromArgb("#EF4444");
                resources["WarningColor"] = Color.FromArgb("#F59E0B");
                resources["InfoColor"] = Color.FromArgb("#3B82F6");

                // Category colors
                resources["FoodColor"] = Color.FromArgb("#FF9800");
                resources["TransportColor"] = Color.FromArgb("#2196F3");
                resources["EntertainmentColor"] = Color.FromArgb("#9C27B0");
                resources["UtilitiesColor"] = Color.FromArgb("#795548");
                resources["HealthColor"] = Color.FromArgb("#F44336");
                resources["ShoppingColor"] = Color.FromArgb("#FFC107");
                resources["SalaryColor"] = Color.FromArgb("#4CAF50");
                resources["InvestmentColor"] = Color.FromArgb("#009688");
                resources["OtherColor"] = Color.FromArgb("#607D8B");
            }
            else
            {
                resources["BackgroundColor"] = Color.FromArgb("#F8FAFF");
                resources["CardBackground"] = Colors.White;
                resources["PrimaryText"] = Color.FromArgb("#1F2937");
                resources["SecondaryText"] = Color.FromArgb("#6B7280");
                resources["BorderColor"] = Color.FromArgb("#E5E7EB");
                resources["PrimaryColor"] = Color.FromArgb("#667EEA");
                resources["HeaderBackground"] = Color.FromArgb("#667EEA");
                resources["HeaderText"] = Colors.White;
                resources["SuccessColor"] = Color.FromArgb("#10B981");
                resources["DangerColor"] = Color.FromArgb("#EF4444");
                resources["WarningColor"] = Color.FromArgb("#F59E0B");
                resources["InfoColor"] = Color.FromArgb("#3B82F6");

                // Category colors
                resources["FoodColor"] = Color.FromArgb("#FF9800");
                resources["TransportColor"] = Color.FromArgb("#2196F3");
                resources["EntertainmentColor"] = Color.FromArgb("#9C27B0");
                resources["UtilitiesColor"] = Color.FromArgb("#795548");
                resources["HealthColor"] = Color.FromArgb("#F44336");
                resources["ShoppingColor"] = Color.FromArgb("#FFC107");
                resources["SalaryColor"] = Color.FromArgb("#4CAF50");
                resources["InvestmentColor"] = Color.FromArgb("#009688");
                resources["OtherColor"] = Color.FromArgb("#607D8B");
            }
        }

        public static void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == AppThemeMode.Light ? AppThemeMode.Dark : AppThemeMode.Light;
        }
    }
}