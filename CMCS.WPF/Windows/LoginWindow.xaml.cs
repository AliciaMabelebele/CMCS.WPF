using System.Windows;
using System.Windows.Input;
using CMCS.WPF.Services;

namespace CMCS.WPF.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorMessage.Visibility = Visibility.Collapsed;

            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both email and password.");
                return;
            }

            if (AuthenticationService.Instance.Login(email, password))
            {
                var dashboardWindow = new DashboardWindow();
                dashboardWindow.Show();
                this.Close();
            }
            else
            {
                ShowError("Invalid email or password. Please try again.");
            }
        }

        private void RegisterLink_Click(object sender, MouseButtonEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }
}