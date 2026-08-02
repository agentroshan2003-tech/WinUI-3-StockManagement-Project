using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinUIMvvmApp1.Pages;
using WinUIMvvmApp1.ViewModels;
using Windows.UI;

namespace WinUIMvvmApp1
{
    public sealed partial class MainPage : Page
    {
        public static MainPage? Current { get; private set; }

        public MainPageViewModel ViewModel { get; } = new();

        public MainPage()
        {
            this.InitializeComponent();
            Current = this;

            ContentFrame.Navigate(typeof(DashboardPage));
            LoadCurrentUser();
            RefreshCompanyHeader();
            _ = CheckConnectionAsync();
        }

        public void RefreshCompanyHeader()
        {
            TopBarCompanyText.Text = App.Company.GetCompanyName();

            var city = App.Company.GetCompanyCity();
            var hasCity = !string.IsNullOrWhiteSpace(city);
            TopBarCityText.Text = city;
            TopBarCityText.Visibility = hasCity ? Visibility.Visible : Visibility.Collapsed;
            TopBarCitySeparator.Visibility = hasCity ? Visibility.Visible : Visibility.Collapsed;
        }

        private async Task CheckConnectionAsync()
        {
            ConnectionStatusText.Text = "Checking...";
            ConnectionDot.Fill = new SolidColorBrush(Color.FromArgb(255, 154, 165, 199));

            var connected = await App.Data.CheckConnectionAsync();

            ConnectionStatusText.Text = connected ? "Database Connected" : "Database Offline";
            ConnectionDot.Fill = new SolidColorBrush(connected
                ? Color.FromArgb(255, 46, 204, 113)
                : Color.FromArgb(255, 231, 76, 60));
        }

        private void LoadCurrentUser()
        {
            var email = App.Auth.CurrentSession?.User?.Email;

            if (string.IsNullOrWhiteSpace(email))
            {
                UserEmailText.Text = "Not signed in";
                UserInitialText.Text = "?";
                FlyoutUserEmailText.Text = "Not signed in";
                FlyoutUserInitialText.Text = "?";
                return;
            }

            UserEmailText.Text = email;
            UserInitialText.Text = email[..1].ToUpperInvariant();
            FlyoutUserEmailText.Text = email;
            FlyoutUserInitialText.Text = email[..1].ToUpperInvariant();
        }

        private void NavDashboard(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(DashboardPage));
            SetActiveNav(DashboardNavButton);
        }

        private void NavProducts(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(ProductsPage));
            SetActiveNav(ProductsNavButton);
        }

        private void NavStockEntry(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(StockEntryPage));
            SetActiveNav(StockEntryNavButton);
        }

        private void NavCategories(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(CategoriesPage));
            SetActiveNav(CategoriesNavButton);
        }

        private void NavSuppliers(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(SuppliersPage));
            SetActiveNav(SuppliersNavButton);
        }

        private void NavUsers(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(StaffPage));
            SetActiveNav(UsersNavButton);
        }

        private void NavWarehouses(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(WarehousesPage));
            SetActiveNav(WarehousesNavButton);
        }

        private void NavSettings(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
            SetActiveNav(SettingsNavButton);
        }

        private async void Logout_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuButton.Flyout?.Hide();
            await App.Auth.SignOutAsync();
            ((MainWindow)App.Window).NavigateToLogin();
        }

        private async void Language_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuButton.Flyout?.Hide();
            await new ContentDialog
            {
                Title = "Language",
                Content = "Language selection is coming soon. The app currently runs in English.",
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            }.ShowAsync();
        }

        private async void GetHelp_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuButton.Flyout?.Hide();
            await new ContentDialog
            {
                Title = "Get Help",
                Content = "For support, contact your system administrator or the app developer.",
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            }.ShowAsync();
        }

        private async void Subscription_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuButton.Flyout?.Hide();
            await new ContentDialog
            {
                Title = "Subscription",
                Content = "You're on the free tier. Subscription plans are coming soon.",
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            }.ShowAsync();
        }

        private void SetActiveNav(Button active)
        {
            var activeStyle = (Style)Application.Current.Resources["NavButtonActiveStyle"];
            var normalStyle = (Style)Application.Current.Resources["NavButtonStyle"];

            DashboardNavButton.Style = normalStyle;
            ProductsNavButton.Style = normalStyle;
            StockEntryNavButton.Style = normalStyle;
            CategoriesNavButton.Style = normalStyle;
            SuppliersNavButton.Style = normalStyle;
            UsersNavButton.Style = normalStyle;
            WarehousesNavButton.Style = normalStyle;
            SettingsNavButton.Style = normalStyle;

            active.Style = activeStyle;
        }
    }
}