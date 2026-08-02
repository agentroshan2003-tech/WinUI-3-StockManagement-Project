using Microsoft.UI.Xaml;
using WinUIMvvmApp1.Pages;

namespace WinUIMvvmApp1
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("Assets/AppIcon.ico");
        }

        public void NavigateToLogin() => RootFrame.Navigate(typeof(LoginPage));

        public void NavigateToMain() => RootFrame.Navigate(typeof(MainPage));
    }
}