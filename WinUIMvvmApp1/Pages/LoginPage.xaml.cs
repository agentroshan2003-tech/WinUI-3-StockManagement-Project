using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class LoginPage : Page
    {
        private bool _isSignUpMode;

        public LoginPage()
        {
            this.InitializeComponent();
        }

        private void ToggleMode_Click(object sender, RoutedEventArgs e)
        {
            _isSignUpMode = !_isSignUpMode;
            ErrorText.Visibility = Visibility.Collapsed;

            if (_isSignUpMode)
            {
                TitleText.Text = "Create Account";
                PrimaryActionButton.Content = "Sign Up";
                ToggleLabelText.Text = "Already have an account?";
                ToggleModeButton.Content = "Sign In";
            }
            else
            {
                TitleText.Text = "Sign In";
                PrimaryActionButton.Content = "Sign In";
                ToggleLabelText.Text = "Don't have an account?";
                ToggleModeButton.Content = "Sign Up";
            }
        }

        private async void PrimaryAction_Click(object sender, RoutedEventArgs e)
        {
            var email = EmailBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter both email and password.");
                return;
            }

            SetBusy(true);

            try
            {
                var session = _isSignUpMode
                    ? await App.Auth.SignUpAsync(email, password)
                    : await App.Auth.SignInAsync(email, password);

                if (session is null)
                {
                    ShowError(_isSignUpMode
                        ? "Sign up succeeded but requires email confirmation, or an error occurred."
                        : "Invalid email or password.");
                    return;
                }

                ((MainWindow)App.Window).NavigateToMain();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void SetBusy(bool busy)
        {
            LoadingRing.IsActive = busy;
            PrimaryActionButton.IsEnabled = !busy;
            ToggleModeButton.IsEnabled = !busy;
        }
    }
}