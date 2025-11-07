using System;
using Coinwise.Services;
using Microsoft.Maui.Controls;

namespace Coinwise.Views
{
    public partial class RegisterPage : ContentPage
    {
        private bool isPasswordVisible = false;
        private bool isConfirmVisible = false;

        public RegisterPage()
        {
            InitializeComponent();
        }

        // Toggle password visibility
        private void OnTogglePasswordVisibilityClicked(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            passEntry.IsPassword = !isPasswordVisible;

            if (sender is ImageButton button)
                button.Source = isPasswordVisible ? "eye_on_icon.png" : "eye_off_icon.png";
        }

        private void OnToggleConfirmPasswordVisibilityClicked(object sender, EventArgs e)
        {
            isConfirmVisible = !isConfirmVisible;
            confirmEntry.IsPassword = !isConfirmVisible;

            if (sender is ImageButton button)
                button.Source = isConfirmVisible ? "eye_on_icon.png" : "eye_off_icon.png";
        }

        // Sign up logic
        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            msg.Text = "";

            if (!termsCheckBox.IsChecked)
            {
                msg.Text = "You must agree to the Terms and Privacy Policy.";
                return;
            }

            string name = nameEntry.Text?.Trim();
            string email = emailEntry.Text?.Trim();
            string pass = passEntry.Text;
            string confirm = confirmEntry.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(confirm))
            {
                msg.Text = "Please fill out all fields.";
                return;
            }

            if (pass != confirm)
            {
                msg.Text = "Passwords do not match.";
                return;
            }

            // Call your AuthService to register
            bool success = await AuthService.RegisterAsync(name, email, pass);

            if (success)
            {
                await DisplayAlert("Success", "Account created successfully!", "OK");

                // Navigate to LoginPage using AppShell route
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
            }
            else
            {
                msg.Text = "Email already exists.";
            }
        }

        // Navigate to LoginPage
        private async void OnLoginTapped(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }

        // Show Terms & Privacy Policy
        private async void OnTermsPolicyTapped(object sender, TappedEventArgs e)
        {
            await DisplayAlert("Terms & Privacy Policy", "This is where your policy content will appear.", "OK");
        }
    }
}

