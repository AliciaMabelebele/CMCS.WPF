using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using CMCS.WPF.Models;
using CMCS.WPF.Services;

namespace CMCS.WPF.Windows
{
    public partial class ClaimHistoryWindow : Window
    {
        private User? _currentUser;
        private List<Claim> _allClaims = new List<Claim>();

        public ClaimHistoryWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _currentUser = AuthenticationService.Instance.CurrentUser;

            if (_currentUser == null)
            {
                MessageBox.Show("Please login first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
                return;
            }

            // Ensure UI is ready before loading data
            LoadClaims();
        }

        private void LoadClaims()
        {
            try
            {
                var context = DatabaseService.Instance.Context;

                _allClaims = context.Claims
                    .Include(c => c.Documents)
                    .Where(c => c.LecturerId == _currentUser!.UserId)
                    .OrderByDescending(c => c.SubmissionDate)
                    .ToList();

                UpdateSummary();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading claims: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateSummary()
        {
            int totalClaims = _allClaims?.Count ?? 0;
            int pendingClaims = _allClaims?.Count(c => c.Status == "Pending") ?? 0;
            decimal totalAmount = _allClaims?.Where(c => c.Status == "Approved").Sum(c => c.TotalAmount) ?? 0m;

            if (SummaryText != null)
            {
                SummaryText.Text = $"{totalClaims} total claims | {pendingClaims} pending | R {totalAmount:N2} approved";
            }
        }

        private void ApplyFilter()
        {
            // Defensive: ensure named UI elements are available
            if (ClaimsDataGrid == null || StatusFilterComboBox == null || NoDataText == null) return;
            ApplyFilter(ClaimsDataGrid);
        }

        private void ApplyFilter(DataGrid claimsDataGrid)
        {
            if (claimsDataGrid == null) return;

            // Safely get selected status; default to "All" when null
            var comboItem = StatusFilterComboBox.SelectedItem as ComboBoxItem;
            var selectedStatus = comboItem?.Content?.ToString() ?? "All";

            List<Claim> filteredClaims;
            if (selectedStatus == "All")
            {
                filteredClaims = _allClaims ?? new List<Claim>();
            }
            else
            {
                filteredClaims = (_allClaims ?? new List<Claim>()).Where(c => string.Equals(c.Status, selectedStatus, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            claimsDataGrid.ItemsSource = filteredClaims;

            bool hasAny = filteredClaims.Any();
            NoDataText.Visibility = hasAny ? Visibility.Collapsed : Visibility.Visible;
            ClaimsDataGrid.Visibility = hasAny ? Visibility.Visible : Visibility.Collapsed;
        }

        private void StatusFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            // Ignore initial SelectionChanged events before the Window is fully loaded
            if (!IsLoaded) return;
            ApplyFilter();
        }

        private void ClaimsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ClaimsDataGrid == null) return;

            if (ClaimsDataGrid.SelectedItem is Claim selectedClaim)
            {
                var detailsWindow = new ClaimDetailsWindow(selectedClaim.ClaimId);
                detailsWindow.ShowDialog();
                LoadClaims(); // Refresh in case status changed
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Try to reuse existing dashboard window when present
            var dashboardWindow = Application.Current.Windows
                .OfType<DashboardWindow>()
                .FirstOrDefault();

            if (dashboardWindow != null)
            {
                dashboardWindow.Show();
                dashboardWindow.Activate();
            }
            else
            {
                dashboardWindow = new DashboardWindow();
                dashboardWindow.Show();
            }

            this.Close();
        }
    }
}