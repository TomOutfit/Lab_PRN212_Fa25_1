using System;
using System.Windows;
using BusinessObjects.Models;
using Services;
using Services.Interfaces;

namespace ProductManagement
{
    public partial class LoginWindow : Window
    {
        private readonly IAccountMemberService _accountService;

        public LoginWindow()
        {
            InitializeComponent();
            _accountService = new AccountMemberService();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string? username = txtUser.Text?.Trim();
                string password = txtPass.Password;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Username and password cannot be empty!", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var account = _accountService.GetAccountByCredentials(username, password);
                if (account == null)
                {
                    MessageBox.Show("Login failed! Incorrect username or password.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(account.FullName) || string.IsNullOrWhiteSpace(account.EmailAddress))
                {
                    MessageBox.Show("Account data is incomplete!", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                this.Hide();
                MainWindow mainWindow = new MainWindow(new ProductService(), new CategoryService());
                mainWindow.Closed += (s, args) => this.Close(); // Close LoginWindow when MainWindow closes
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during login: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}