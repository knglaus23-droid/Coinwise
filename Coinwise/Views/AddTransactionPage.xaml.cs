using Coinwise.Models;
using Coinwise.Services;
using System;
using Microsoft.Maui.Controls;

namespace Coinwise.Views
{
    public partial class AddTransactionPage : ContentPage
    {
        public AddTransactionPage()
        {
            InitializeComponent();

            categoryPicker.ItemsSource = new string[] { "Income", "Expense", "Other" };
            datePicker.Date = DateTime.Now;
        }

        private void OnSaveButton_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(titleEntry.Text) || string.IsNullOrEmpty(amountEntry.Text))
            {
                DisplayAlert("Error", "Please fill all fields", "OK");
                return;
            }

            var transaction = new Coinwise.Models.Transaction
            {
                Title = titleEntry.Text,
                Amount = decimal.Parse(amountEntry.Text),
                Category = categoryPicker.SelectedItem?.ToString() ?? "Other",
                Date = datePicker.Date
            };

            DatabaseService.Instance.AddTransaction(transaction);

            DisplayAlert("Success", "Transaction added successfully!", "OK");

            Navigation.PopAsync();
        }
        private void OnCancelClicked(object sender, EventArgs e)
        {
            Navigation.PopAsync();

        }
    }
}
    

