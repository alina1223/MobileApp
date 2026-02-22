using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MoneyAppSimple
{
    public partial class App : Application
    {
        public App()
        {
            Console.WriteLine("==================================");
            Console.WriteLine("🚀 App: Constructor apelat");
            Console.WriteLine("📅 Data: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("📱 Platforma: " + DeviceInfo.Platform);
            Console.WriteLine("==================================");

            
            LogLifecycle("Constructor", "onCreate() - Prima inițializare");

            InitializeComponent();

            Console.WriteLine("🔧 App: Inițializare componente...");

           
            LogLifecycle("Initialize", "LocalizationManager.Initialize()");
            LocalizationManager.Initialize();

            LogLifecycle("Initialize", "TranslationService.Initialize()");
            TranslationService.Initialize();

            LogLifecycle("Initialize", "CurrencyManager.Initialize()");
            CurrencyManager.Initialize();

            LogLifecycle("Initialize", "ThemeManager.Initialize()");
            ThemeManager.Initialize();

            LogLifecycle("Initialize", "TransactionManager.LoadData()");
            TransactionManager.LoadData();

            LogLifecycle("Initialize", "LocalizationManager.LoadAutoTranslations()");
            LocalizationManager.LoadAutoTranslations();

            Console.WriteLine("🏠 App: Creare AppShell...");
            MainPage = new AppShell();

            LogLifecycle("Constructor", "App complet inițializat");
            Console.WriteLine("✅ App: Aplicația este gata!");
            Console.WriteLine("==================================");
        }

        protected override void OnStart()
        {
            base.OnStart();
            LogLifecycle("OnStart", "Aplicația pornește - echivalent cu onStart()");

            Console.WriteLine("📱 Stare aplicație: ACTIVE");
            Console.WriteLine("💰 Sold curent: " + TransactionManager.CurrentBalance);
            Console.WriteLine("👤 Utilizator: " + TransactionManager.UserName);

            
            LocalizationManager.Initialize();
            CurrencyManager.Initialize();
            ThemeManager.ApplyTheme(ThemeManager.CurrentTheme);
        }

        protected override void OnSleep()
        {
            base.OnSleep();
            LogLifecycle("OnSleep", "Aplicația intră în fundal - echivalent cu onPause()");

            Console.WriteLine("💾 Salvarea datelor în starea onSleep()...");

          
            LocalizationManager.SaveAutoTranslations();
            TransactionManager.AutoSave();

            Console.WriteLine("😴 Stare aplicație: IN BACKGROUND");
            Console.WriteLine("==================================");
        }

        protected override void OnResume()
        {
            base.OnResume();
            LogLifecycle("OnResume", "Aplicația revine în prim-plan - echivalent cu onResume()");

            Console.WriteLine("🔄 Reîncărcarea datelor în starea onResume()...");

           
            LocalizationManager.LoadAutoTranslations();

            Console.WriteLine("🔔 Stare aplicație: ACTIVE DINOU");
            Console.WriteLine("📊 Tranzacții: " + TransactionManager.Transactions.Count);
            Console.WriteLine("🎯 Obiective: " + TransactionManager.Goals.Count);
            Console.WriteLine("==================================");
        }

        private void LogLifecycle(string method, string description)
        {
            Console.WriteLine($"🔄 App.{method}: {description}");
            Console.WriteLine($"   Timp: {DateTime.Now:HH:mm:ss.fff}");
            Console.WriteLine($"   Memorie: {GC.GetTotalMemory(false) / 1024 / 1024:F2} MB");
        }
    }
}