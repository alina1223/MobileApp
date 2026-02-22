namespace MoneyAppSimple
{
    /// <summary>
    /// Niveluri de prioritate pentru Spinner (Partea F)
    /// Echivalent cu res/values/arrays.xml în Android
    /// </summary>
    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }

    public static class PriorityLevelExtensions
    {
        public static string GetDisplayName(this PriorityLevel priority)
        {
            return priority switch
            {
                PriorityLevel.Low => "Scăzută",
                PriorityLevel.Medium => "Medie",
                PriorityLevel.High => "Ridicată",
                _ => "Medie"
            };
        }

        public static List<string> GetAllPriorityLevels()
        {
            return new List<string>
            {
                PriorityLevel.Low.GetDisplayName(),
                PriorityLevel.Medium.GetDisplayName(),
                PriorityLevel.High.GetDisplayName()
            };
        }
    }
}