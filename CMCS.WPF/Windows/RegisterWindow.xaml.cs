using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CMCS.WPF.Services;

namespace CMCS.WPF.Windows
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorMessage.Visibility = Visibility.Collapsed;

            if (!ValidateInputs())
            {
                return;
            }

            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString()!;
            string department = DepartmentTextBox.Text.Trim();

            if (AuthenticationService.Instance.Register(firstName, lastName, email, password, role, department))
            {
                MessageBox.Show("Account created successfully! Please login.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            else
            {
                ShowError("Email already exists. Please use a different email.");
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                ShowError("Please enter your first name.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                ShowError("Please enter your last name.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                ShowError("Please enter your email address.");
                return false;
            }

            if (!EmailTextBox.Text.Contains("@"))
            {
                ShowError("Please enter a valid email address.");
                return false;
            }

            if (string.IsNullOrEmpty(PasswordBox.Password))
            {
                ShowError("Please enter a password.");
                return false;
            }

            if (PasswordBox.Password.Length < 6)
            {
                ShowError("Password must be at least 6 characters long.");
                return false;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ShowError("Passwords do not match.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(DepartmentTextBox.Text))
            {
                ShowError("Please enter your department.");
                return false;
            }

            return true;
        }

        private void LoginLink_Click(object sender, MouseButtonEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }
}