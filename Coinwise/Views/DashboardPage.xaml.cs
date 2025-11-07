using System;
using Coinwise.Models;
using Coinwise.Services;

namespace Coinwise.Views
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            balanceLabel.Text = "₱20,000.00";
            incomeLabel.Text = "₱50,000.00";
            expenseLabel.Text = "₱30,000.00";

            var transactions = new List<Transaction>
            {
                new Transaction { Title = "Salary", Amount = 40000 },
                new Transaction { Title = "Groceries", Amount = -10000 },
                new Transaction { Title = "Transport", Amount = -5000 }
            };

            transactionList.ItemsSource = transactions;
        }

        private async void OnAddTransactionClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddTransactionPage());
        }
    }
    public class Transaction
    {
        public string Title { get; set; }
        public double Amount { get; set; }
        public string Type => Amount >= 0 ? "Income" : "Expense";
    }
}
