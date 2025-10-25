using System.Linq;
using System.Windows;
using System.Windows.Input;
using CMCS.WPF.Models;
using CMCS.WPF.Services;

namespace CMCS.WPF.Windows
{
    public partial class DashboardWindow : Window
    {
        private User? _currentUser;

        public DashboardWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _currentUser = AuthenticationService.Instance.CurrentUser;

            if (_currentUser == null)
            {
                MessageBox.Show("Please login first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
                return;
            }

            WelcomeText.Text = $"Welcome, {_currentUser.FirstName} {_currentUser.LastName}";
            RoleText.Text = _currentUser.Role;
            EmailText.Text = _currentUser.Email;
            DepartmentText.Text = _currentUser.Department;
            MemberSinceText.Text = _currentUser.CreatedDate.ToString("dd MMMM yyyy");

            if (_currentUser.Role == "Lecturer")
            {
                LecturerPanel.Visibility = Visibility.Visible;
                ReviewerPanel.Visibility = Visibility.Collapsed;
            }
            else if (_currentUser.Role == "Coordinator" || _currentUser.Role == "Manager")
            {
                LecturerPanel.Visibility = Visibility.Collapsed;
                ReviewerPanel.Visibility = Visibility.Visible;
                ReviewerTitle.Text = $"{_currentUser.Role} Actions";

                // Show pending claims count
                var context = DatabaseService.Instance.Context;
                int pendingCount = context.Claims.Count(c => c.Status == "Pending");
                PendingCountText.Text = $"{pendingCount} pending claim(s) awaiting review";
            }
        }

        private void SubmitClaim_Click(object sender, MouseButtonEventArgs e)
        {
            var submitWindow = new SubmitClaimWindow();
            submitWindow.Show();
            this.Close();
        }

        private void ViewHistory_Click(object sender, MouseButtonEventArgs e)
        {
            var historyWindow = new ClaimHistoryWindow();
            historyWindow.Show();
            this.Close();
        }

        private void ViewPendingClaims_Click(object sender, MouseButtonEventArgs e)
        {
            var pendingWindow = new PendingClaimsWindow();
            pendingWindow.Show();
            this.Close();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AuthenticationService.Instance.Logout();
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}