namespace MoneyAppSimple
{
    /// <summary>
    /// Константы для ключей передачи данных между Activity (аналог Intent extras в Android)
    /// Часть D: Transmiterea și recuperarea datelor
    /// </summary>
    public static class IntentKeys
    {
        // Ключи для передачи данных (putExtra)
        public const string EXTRA_USER_MESSAGE = "USER_MESSAGE";
        public const string EXTRA_USER_AGE = "USER_AGE";
        public const string EXTRA_PRIORITY = "PRIORITY";
        public const string EXTRA_TRANSACTION_TYPE = "TRANSACTION_TYPE";
        
        // Ключи для результата (setResult)
        public const string RESULT_STATUS = "STATUS";
        public const string RESULT_SUCCESS_MESSAGE = "Date procesate cu succes";
        
        // Константы для Intent Actions (Implicit Intents)
        public const string ACTION_VIEW = "android.intent.action.VIEW";
        public const string ACTION_SEND = "android.intent.action.SEND";
        
        // URI для Implicit Intents
        public const string URI_CEITI_WEB = "https://www.ceiti.md";
        public const string URI_CEITI_LOCATION = "geo:47.0163,28.8052?q=CEITI";
    }
}