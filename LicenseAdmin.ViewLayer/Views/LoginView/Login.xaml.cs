using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Views.MainView;
using System.Windows;

namespace LicenseAdmin.ViewLayer.Views.LoginView
{
    /// <summary>
    /// Handles the login window.
    /// </summary>
    public partial class Login : Window
    {
        private readonly AuthenticationService _authenticationService;

        public Login()
        {
            InitializeComponent();

            _authenticationService =
                new AuthenticationService();
        }

        private void LoginButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string username =
                UsernameTextBox.Text.Trim();

            string password =
                PasswordBox.Password;

            if (_authenticationService.Login(
                username,
                password))
            {
                MainWindow mainWindow =
                    new MainWindow();

                mainWindow.Show();
                Close();
            }
            else
            {
                MessageBox.Show(
                    "نام کاربری یا رمز عبور صحیح نیست.",
                    "ورود ناموفق",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}