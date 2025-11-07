using System;
using Coinwise.Services;

namespace Coinwise.Views
{
    public partial class LoginPage : ContentPage
    {
        private bool isPasswordVisible = false;

        public LoginPage()
        {
            InitializeComponent();
        }

        private void OnTogglePasswordVisibilityClicked(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            passwordEntry.IsPassword = !isPasswordVisible;

            var button = sender as ImageButton;
            button.Source = isPasswordVisible ? "eye_on_icon.png" : "eye_off_icon.png";
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            msg.Text = "";

            var email = emailEntry.Text?.Trim();
            var pass = passwordEntry.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                msg.Text = "Please enter both email and password.";
                return;
            }

            bool success = await AuthService.LoginAsync(email, pass);

            if (success)
            {
                await DisplayAlert("Success", "Login successful!", "OK");
                await Navigation.PushAsync(new DashboardPage());
            }
            else
            {
                msg.Text = "Invalid email or password.";
            }
        }

        private async void OnRegisterTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}
