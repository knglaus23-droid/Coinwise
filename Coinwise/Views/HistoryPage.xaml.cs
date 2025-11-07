using Coinwise.Models;
using Coinwise.Services;
using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace Coinwise.Views
{
    public partial class HistoryPage : ContentPage
    {
        public HistoryPage()
        {
            InitializeComponent();
            LoadTransactionsAsync(); // Call the async loader
        }

        // Async method to load transactions
        private async void LoadTransactionsAsync()
        {
            var transactions = await DatabaseService.Instance.GetTransactionsAsync();

            // Bind to ListView
            transactionsListView.ItemsSource = transactions;
        }
    }
}
