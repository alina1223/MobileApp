using Microsoft.Maui.Graphics;

namespace MoneyAppSimple
{
    public enum TransactionType
    {
        Income,
        Expense
    }

    public class Transaction
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public string Notes { get; set; }
        public string Icon { get; set; }
        public Color Color { get; set; }

        // Sunt două proprietăți - una pentru text formatat, alta pentru culoare
        public string FormattedAmount
        {
            get
            {
                return Type == TransactionType.Income
                    ? $"+{CurrencyManager.FormatCurrency(Amount)}"
                    : $"-{CurrencyManager.FormatCurrency(Amount)}";
            }
        }

        // Proprietate pentru culoarea sumei (verde pentru venit, roșu pentru cheltuială)
        public Color AmountColor
        {
            get
            {
                return Type == TransactionType.Income
                    ? GetSuccessColor()
                    : GetDangerColor();
            }
        }

        public string DateDisplay => Date.ToString("dd MMM yyyy");
        public string TimeDisplay => Date.ToString("HH:mm");

        // Свойство для отображения суммы в MDL (оригинальной)
        public string OriginalAmount => Type == TransactionType.Income
            ? $"+{Amount:N2} MDL"
            : $"-{Amount:N2} MDL";

        // Свойство для получения динамического цвета в зависимости от категории и темы
        public Color DynamicColor
        {
            get
            {
                if (Color != null)
                    return Color;

                // Если цвет не установлен, генерируем в зависимости от категории
                return Category?.ToLower() switch
                {
                    "salariu" => GetSuccessColor(),
                    "freelance" => Color.FromArgb("#3B82F6"),
                    "investiții" => Color.FromArgb("#06B6D4"),
                    "mâncare" => Color.FromArgb("#FF9800"),
                    "transport" => Color.FromArgb("#2196F3"),
                    "divertisment" => Color.FromArgb("#9C27B0"),
                    "utilități" => Color.FromArgb("#795548"),
                    "sănătate" => Color.FromArgb("#F44336"),
                    "cumpărături" => Color.FromArgb("#FFC107"),
                    "bonus" or "cadou" => GetSuccessColor(),
                    _ => Type == TransactionType.Income ? GetSuccessColor() : GetDangerColor()
                };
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
    }
}