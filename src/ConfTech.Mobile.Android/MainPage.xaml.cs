namespace ConfTech.Mobile.Android;

public partial class MainPage : ContentPage
{
#if ANDROID
    private const string OrdersUrl = "http://10.0.2.2:5082/";
#else
    private const string OrdersUrl = "http://localhost:5082/";
#endif

    public MainPage()
    {
        InitializeComponent();
        OrderWebView.Navigated += (_, e) => ErrorPanel.IsVisible = e.Result != WebNavigationResult.Success;
        OrderWebView.Source = OrdersUrl;
    }

    private void OnRetryClicked(object? sender, EventArgs e)
    {
        ErrorPanel.IsVisible = false;
        OrderWebView.Source = OrdersUrl;
    }
}
