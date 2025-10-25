using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using CMCS.WPF.Models;
using CMCS.WPF.Services;

namespace CMCS.WPF.Windows
{
    public partial class PendingClaimsWindow : Window
    {
        private User? _currentUser;

        public PendingClaimsWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _currentUser = AuthenticationService.Instance.CurrentUser;

            if (_currentUser == null || (_currentUser.Role != "Coordinator" && _currentUser.Role != "Manager"))
            {
                MessageBox.Show("Only coordinators and managers can review claims.", "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Close();
                return;
            }

            LoadPendingClaims();
        }

        private void LoadPendingClaims()
        {
            try
            {
                var context = DatabaseService.Instance.Context;

                var pendingClaims = context.Claims
                    .Include(c => c.Lecturer)
                    .Include(c => c.Documents)
                    .Where(c => c.Status == "Pending")
                    .OrderBy(c => c.SubmissionDate)
                    .Select(c => new
                    {
                        c.ClaimId,
                        LecturerName = c.Lecturer!.FirstName + " " + c.Lecturer.LastName,
                        Department = c.Lecturer.Department,
                        c.SubmissionDate,
                        c.HoursWorked,
                        c.HourlyRate,
                        c.TotalAmount,
                        c.Notes
                    })
                    .ToList();

                ClaimsDataGrid.ItemsSource = pendingClaims;

                int claimCount = pendingClaims.Count;
                decimal totalAmount = pendingClaims.Sum(c => c.TotalAmount);
                SummaryText.Text = $"{claimCount} pending claims | Total value: R {totalAmount:N2}";

                if (pendingClaims.Any())
                {
                    NoDataText.Visibility = Visibility.Collapsed;
                    ClaimsDataGrid.Visibility = Visibility.Visible;
                }
                else
                {
                    NoDataText.Visibility = Visibility.Visible;
                    ClaimsDataGrid.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pending claims: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClaimsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ClaimsDataGrid.SelectedItem != null)
            {
                var selectedItem = ClaimsDataGrid.SelectedItem;
                var claimIdProperty = selectedItem.GetType().GetProperty("ClaimId");
                if (claimIdProperty != null)
                {
                    int claimId = (int)claimIdProperty.GetValue(selectedItem)!;
                    var detailsWindow = new ClaimDetailsWindow(claimId);
                    detailsWindow.ShowDialog();
                    LoadPendingClaims(); // Refresh after review
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var dashboardWindow = new DashboardWindow();
            dashboardWindow.Show();
            this.Close();
        }
    }
}