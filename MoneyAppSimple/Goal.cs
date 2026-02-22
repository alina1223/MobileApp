using Microsoft.Maui.Graphics;

namespace MoneyAppSimple
{
    public class Goal
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime CompletedDate { get; set; }
        public string Icon { get; set; }
        public Color Color { get; set; }
        public bool IsCompleted { get; set; }

        public decimal ProgressPercentage => TargetAmount > 0 ? (CurrentAmount / TargetAmount) * 100 : 0;
        public int DaysRemaining => (Deadline - DateTime.Now).Days;
        public bool IsOverdue => DaysRemaining < 0 && !IsCompleted;
        public decimal AmountNeeded => TargetAmount - CurrentAmount;
        public decimal DailySavingsNeeded => DaysRemaining > 0 ? AmountNeeded / DaysRemaining : 0;

        // Обновлено для использования CurrencyManager
        public string ProgressText => $"{CurrencyManager.FormatCurrency(CurrentAmount)} / {CurrencyManager.FormatCurrency(TargetAmount)}";

        public string DeadlineText => IsCompleted ? "Completat" :
                                     IsOverdue ? "Depășit" :
                                     $"{DaysRemaining} zile rămase";

        // MODIFICAT: Proprietate pentru culoarea statusului
        public Color StatusColor
        {
            get
            {
                if (IsCompleted)
                    return GetSuccessColor();
                if (IsOverdue)
                    return GetDangerColor();
                if (CurrentAmount < TargetAmount * 0.5m) // Mai puțin de 50% completat
                    return GetWarningColor();
                if (CurrentAmount < TargetAmount * 0.8m) // Între 50% și 80% completat
                    return GetInfoColor();
                return GetPrimaryColor(); // Peste 80% completat
            }
        }

        // MODIFICAT: Proprietate pentru culoarea textului titlului
        public Color TitleColor
        {
            get
            {
                if (IsCompleted)
                    return GetSuccessColor();
                if (IsOverdue)
                    return GetDangerColor();
                return GetWarningColor(); // Galben pentru obiective neatinse
            }
        }

        // MODIFICAT: Proprietate pentru culoarea procentelor
        public Color PercentageColor
        {
            get
            {
                if (IsCompleted)
                    return GetSuccessColor();
                if (IsOverdue)
                    return GetDangerColor();
                return GetWarningColor(); // Galben pentru obiective neatinse
            }
        }

        // Metode helper pentru a obține culorile din resurse
        private Color GetSuccessColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("SuccessColor"))
            {
                return (Color)Application.Current.Resources["SuccessColor"];
            }
            return Color.FromArgb("#10B981"); // verde default
        }

        private Color GetDangerColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("DangerColor"))
            {
                return (Color)Application.Current.Resources["DangerColor"];
            }
            return Color.FromArgb("#EF4444"); // roșu default
        }

        private Color GetWarningColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("WarningColor"))
            {
                return (Color)Application.Current.Resources["WarningColor"];
            }
            return Color.FromArgb("#F59E0B"); // galben default
        }

        private Color GetInfoColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("InfoColor"))
            {
                return (Color)Application.Current.Resources["InfoColor"];
            }
            return Color.FromArgb("#3B82F6"); // albastru default
        }

        private Color GetPrimaryColor()
        {
            if (Application.Current?.Resources != null && Application.Current.Resources.ContainsKey("PrimaryColor"))
            {
                return (Color)Application.Current.Resources["PrimaryColor"];
            }
            return Color.FromArgb("#667EEA"); // mov default
        }
    }
}