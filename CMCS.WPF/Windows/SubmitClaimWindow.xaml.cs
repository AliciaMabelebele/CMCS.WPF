using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using CMCS.WPF.Models;
using CMCS.WPF.Services;

namespace CMCS.WPF.Windows
{
    public partial class SubmitClaimWindow : Window
    {
        private User? _currentUser;
        private List<string> _selectedFiles = new List<string>();

        public SubmitClaimWindow()
        {
            InitializeComponent();
            HoursWorkedTextBox.TextChanged += CalculateTotal;
            HourlyRateTextBox.TextChanged += CalculateTotal;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _currentUser = AuthenticationService.Instance.CurrentUser;

            if (_currentUser == null || _currentUser.Role != "Lecturer")
            {
                MessageBox.Show("Only lecturers can submit claims.", "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Close();
                return;
            }
        }

        private void CalculateTotal(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (decimal.TryParse(HoursWorkedTextBox.Text, out decimal hours) &&
                decimal.TryParse(HourlyRateTextBox.Text, out decimal rate))
            {
                decimal total = hours * rate;
                TotalAmountText.Text = $"R {total:N2}";
            }
            else
            {
                TotalAmountText.Text = "R 0.00";
            }
        }

        private void SelectFilesButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Documents|*.pdf;*.docx;*.xlsx;*.png;*.jpg;*.jpeg",
                Title = "Select Supporting Documents"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedFiles = openFileDialog.FileNames.ToList();

                // Validate file sizes
                var invalidFiles = _selectedFiles.Where(f => new FileInfo(f).Length > 5 * 1024 * 1024).ToList();
                if (invalidFiles.Any())
                {
                    MessageBox.Show($"The following files exceed 5MB:\n{string.Join("\n", invalidFiles.Select(Path.GetFileName))}",
                        "File Size Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    _selectedFiles = _selectedFiles.Except(invalidFiles).ToList();
                }

                if (_selectedFiles.Any())
                {
                    SelectedFilesText.Text = $"{_selectedFiles.Count} file(s) selected:\n" +
                        string.Join("\n", _selectedFiles.Select(Path.GetFileName));
                }
                else
                {
                    SelectedFilesText.Text = "No files selected";
                }
            }
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorMessage.Visibility = Visibility.Collapsed;
                SuccessMessage.Visibility = Visibility.Collapsed;

                if (!ValidateInputs())
                {
                    return;
                }

                decimal hours = decimal.Parse(HoursWorkedTextBox.Text);
                decimal rate = decimal.Parse(HourlyRateTextBox.Text);
                decimal total = hours * rate;

                var claim = new Claim
                {
                    LecturerId = _currentUser!.UserId,
                    SubmissionDate = DateTime.Now,
                    HoursWorked = hours,
                    HourlyRate = rate,
                    TotalAmount = total,
                    Status = "Pending",
                    Notes = NotesTextBox.Text.Trim()
                };

                var context = DatabaseService.Instance.Context;
                context.Claims.Add(claim);
                context.SaveChanges();

                // Add documents
                foreach (var filePath in _selectedFiles)
                {
                    var fileInfo = new FileInfo(filePath);
                    var document = new Document
                    {
                        ClaimId = claim.ClaimId,
                        FileName = fileInfo.Name,
                        FileType = fileInfo.Extension,
                        FileSize = fileInfo.Length,
                        FilePath = filePath,
                        UploadDate = DateTime.Now
                    };
                    context.Documents.Add(document);
                }
                context.SaveChanges();

                ShowSuccess("Claim submitted successfully! Redirecting...");

                Task.Delay(1500).ContinueWith(_ =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        var dashboardWindow = new DashboardWindow();
                        dashboardWindow.Show();
                        this.Close();
                    });
                });
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred: {ex.Message}");
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(HoursWorkedTextBox.Text))
            {
                ShowError("Please enter hours worked.");
                return false;
            }

            if (!decimal.TryParse(HoursWorkedTextBox.Text, out decimal hours) || hours <= 0)
            {
                ShowError("Please enter a valid number of hours (greater than 0).");
                return false;
            }

            if (hours > 744) // Max hours in a month (31 days * 24 hours)
            {
                ShowError("Hours worked cannot exceed 744 hours per month.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(HourlyRateTextBox.Text))
            {
                ShowError("Please enter hourly rate.");
                return false;
            }

            if (!decimal.TryParse(HourlyRateTextBox.Text, out decimal rate) || rate <= 0)
            {
                ShowError("Please enter a valid hourly rate (greater than 0).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NotesTextBox.Text))
            {
                ShowError("Please provide notes or description for this claim.");
                return false;
            }

            return true;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var dashboardWindow = new DashboardWindow();
            dashboardWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }

        private void ShowSuccess(string message)
        {
            SuccessMessage.Text = message;
            SuccessMessage.Visibility = Visibility.Visible;
        }
    }
}