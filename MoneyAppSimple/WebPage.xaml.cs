using Microsoft.Maui.Controls;

namespace MoneyAppSimple
{
    public partial class WebPage : ContentPage
    {
        public WebPage(string url)
        {
            InitializeComponent();
            BrowserWebView.Source = url;
        }
    }
}