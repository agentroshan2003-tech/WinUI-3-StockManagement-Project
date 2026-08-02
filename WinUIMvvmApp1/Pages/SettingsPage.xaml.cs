using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinUIMvvmApp1.Services;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            this.InitializeComponent();

            CompanyNameBox.Text = App.Company.GetCompanyName();
            CompanyCityBox.Text = App.Company.GetCompanyCity();
            AdminNameBox.Text = App.Company.GetAdminName();
            AdminEmailBox.Text = App.Company.GetAdminEmail();

            DbUrlBox.Text = App.Connection.GetUrlOverride() ?? "";
            DbAnonKeyBox.Text = App.Connection.GetAnonKeyOverride() ?? "";
        }

        // ===== Inner sidebar navigation =====

        private void ShowCompanyProfile_Click(object sender, RoutedEventArgs e) => ShowPanel(CompanyProfilePanel, CompanyProfileNavButton);
        private void ShowAdminProfile_Click(object sender, RoutedEventArgs e) => ShowPanel(AdminProfilePanel, AdminProfileNavButton);
        private void ShowLanguage_Click(object sender, RoutedEventArgs e) => ShowPanel(LanguagePanel, LanguageNavButton);
        private void ShowDatabase_Click(object sender, RoutedEventArgs e) => ShowPanel(DatabasePanel, DatabaseNavButton);
        private void ShowAboutUs_Click(object sender, RoutedEventArgs e) => ShowPanel(AboutUsPanel, AboutUsNavButton);
        private void ShowPrivacyPolicy_Click(object sender, RoutedEventArgs e) => ShowPanel(PrivacyPolicyPanel, PrivacyPolicyNavButton);

        private void ShowPanel(StackPanel panel, Button navButton)
        {
            CompanyProfilePanel.Visibility = Visibility.Collapsed;
            AdminProfilePanel.Visibility = Visibility.Collapsed;
            LanguagePanel.Visibility = Visibility.Collapsed;
            DatabasePanel.Visibility = Visibility.Collapsed;
            AboutUsPanel.Visibility = Visibility.Collapsed;
            PrivacyPolicyPanel.Visibility = Visibility.Collapsed;
            panel.Visibility = Visibility.Visible;

            var activeStyle = (Style)Resources["SettingsNavButtonActiveStyle"];
            var normalStyle = (Style)Resources["SettingsNavButtonStyle"];

            CompanyProfileNavButton.Style = normalStyle;
            AdminProfileNavButton.Style = normalStyle;
            LanguageNavButton.Style = normalStyle;
            DatabaseNavButton.Style = normalStyle;
            AboutUsNavButton.Style = normalStyle;
            PrivacyPolicyNavButton.Style = normalStyle;

            navButton.Style = activeStyle;
        }

        // ===== Company Profile =====

        private void SaveCompanyProfile_Click(object sender, RoutedEventArgs e)
        {
            App.Company.SetCompanyName(CompanyNameBox.Text);
            App.Company.SetCompanyCity(CompanyCityBox.Text);
            CompanyProfileSavedText.Visibility = Visibility.Visible;

            MainPage.Current?.RefreshCompanyHeader();
        }

        // ===== Admin Profile =====

        private void SaveAdminProfile_Click(object sender, RoutedEventArgs e)
        {
            App.Company.SetAdminName(AdminNameBox.Text);
            App.Company.SetAdminEmail(AdminEmailBox.Text);
            AdminProfileSavedText.Visibility = Visibility.Visible;
        }

        // ===== Database =====

        private async void CheckConnection_Click(object sender, RoutedEventArgs e)
        {
            DbCheckButton.IsEnabled = false;
            DbSaveButton.IsEnabled = false;
            ShowDbStatus("Checking connection...", isError: false);

            var (success, message) = await ConnectionTester.TestAsync(DbUrlBox.Text, DbAnonKeyBox.Text);
            ShowDbStatus(message, isError: !success);

            DbCheckButton.IsEnabled = true;
            DbSaveButton.IsEnabled = true;
        }

        private async void SaveConnection_Click(object sender, RoutedEventArgs e)
        {
            DbCheckButton.IsEnabled = false;
            DbSaveButton.IsEnabled = false;
            ShowDbStatus("Verifying before saving...", isError: false);

            var (success, message) = await ConnectionTester.TestAsync(DbUrlBox.Text, DbAnonKeyBox.Text);

            if (!success)
            {
                ShowDbStatus($"Not saved — {message}", isError: true);
                DbCheckButton.IsEnabled = true;
                DbSaveButton.IsEnabled = true;
                return;
            }

            App.Connection.SaveOverride(DbUrlBox.Text, DbAnonKeyBox.Text);
            ShowDbStatus("Saved. Restart the app to connect using these credentials.", isError: false);

            DbCheckButton.IsEnabled = true;
            DbSaveButton.IsEnabled = true;
        }

        private void ShowDbStatus(string message, bool isError)
        {
            DbStatusText.Text = message;
            DbStatusText.Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources[isError ? "DangerBrush" : "SuccessBrush"];
            DbStatusText.Visibility = Visibility.Visible;
        }
    }
}