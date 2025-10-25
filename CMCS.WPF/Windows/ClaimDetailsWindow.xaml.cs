using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using CMCS.WPF.Models;
using CMCS.WPF.Services;

namespace CMCS.WPF.Windows
{
    public partial class ClaimDetailsWindow : Window
    {
        private int _claimId;
        private Claim? _claim;
        private User? _currentUser;

        public ClaimDetailsWindow(int claimId)
        {
            InitializeComponent();
            _claimId = claimId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _currentUser = AuthenticationService.Instance.CurrentUser;
            LoadClaimDetails();
        }

        private void LoadClaimDetails()
        {
            try
            {
                var context = DatabaseService.Instance.Context;

                _claim = context.Claims
                    .Include(c => c.Lecturer)
                    .Include(c => c.Documents)
                    .FirstOrDefault(c => c.ClaimId == _claimId);

                if (_claim == null)
                {
                    MessageBox.Show("Claim not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                    return;
                }

                // Display claim details
                TitleText.Text = $"Claim #{_claim.ClaimId}";
                StatusText.Text = $"Status: {_claim.Status}";

                LecturerNameText.Text = $"{_claim.Lecturer!.FirstName} {_claim.Lecturer.LastName}";
                LecturerEmailText.Text = _claim.Lecturer.Email;
                DepartmentText.Text = _claim.Lecturer.Department;

                SubmissionDateText.Text = _claim.SubmissionDate.ToString("dd MMMM yyyy");
                HoursWorkedText.Text = _claim.HoursWorked.ToString("N2");
                HourlyRateText.Text = $"R {_claim.HourlyRate:N2}";
                TotalAmountText.Text = $"R {_claim.TotalAmount:N2}";
                NotesText.Text = string.IsNullOrEmpty(_claim.Notes) ? "No notes provided" : _claim.Notes;

                // Display documents
                if (_claim.Documents.Any())
                {
                    DocumentsList.ItemsSource = _claim.Documents;
                    NoDocumentsText.Visibility = Visibility.Collapsed;
                }
                else
                {
                    DocumentsList.Visibility = Visibility.Collapsed;
                    NoDocumentsText.Visibility = Visibility.Visible;
                }

                // Show review information if approved/rejected
                if (_claim.Status == "Approved" || _claim.Status == "Rejected")
                {
                    ReviewPanel.Visibility = Visibility.Visible;

                    if (_claim.Status == "Approved")
                    {
                        ReviewInfoText.Text = $"Approved by {_claim.ApprovedBy} on {_claim.ApprovalDate:dd MMM yyyy}";
                        RejectionReasonText.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        ReviewInfoText.Text = $"Rejected on {_claim.ApprovalDate:dd MMM yyyy}";
                        RejectionReasonText.Text = $"Reason: {_claim.RejectionReason}";
                    }
                }

                // Show action buttons only for coordinators/managers on pending claims
                if (_claim.Status == "Pending" &&
                    _currentUser != null &&
                    (_currentUser.Role == "Coordinator" || _currentUser.Role == "Manager"))
                {
                    ActionButtonsPanel.Visibility = Visibility.Visible;
                    CloseButton.Visibility = Visibility.Collapsed;
                }
                else
                {
                    ActionButtonsPanel.Visibility = Visibility.Collapsed;
                    CloseButton.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading claim details: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to approve this claim for R {_claim!.TotalAmount:N2}?",
                "Confirm Approval",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _claim.Status = "Approved";
                    _claim.ApprovalDate = DateTime.Now;
                    _claim.ApprovedBy = $"{_currentUser!.FirstName} {_currentUser.LastName}";

                    var context = DatabaseService.Instance.Context;
                    context.SaveChanges();

                    MessageBox.Show("Claim approved successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error approving claim: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            // Show rejection reason input
            if (RejectionPanel.Visibility == Visibility.Collapsed)
            {
                RejectionPanel.Visibility = Visibility.Visible;
                return;
            }

            string rejectionReason = RejectionReasonTextBox.Text.Trim();

            if (string.IsNullOrEmpty(rejectionReason))
            {
                MessageBox.Show("Please provide a reason for rejection.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to reject this claim?",
                "Confirm Rejection",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _claim!.Status = "Rejected";
                    _claim.ApprovalDate = DateTime.Now;
                    _claim.RejectionReason = rejectionReason;
                    _claim.ApprovedBy = $"{_currentUser!.FirstName} {_currentUser.LastName}";

                    var context = DatabaseService.Instance.Context;
                    context.SaveChanges();

                    MessageBox.Show("Claim rejected.", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error rejecting claim: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}