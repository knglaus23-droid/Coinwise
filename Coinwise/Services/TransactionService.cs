using System.Collections.Generic;
using System.Threading.Tasks;
using Coinwise.Models;

namespace Coinwise.Services
{
    public static class TransactionService
    {
        private static List<Transaction> _transactions = new List<Transaction>();

        public static Task<List<Transaction>> GetAllTransactionsAsync()
        {
            return Task.FromResult(_transactions);
        }

        public static Task SaveTransactionAsync(Transaction transaction)
        {
            _transactions.Add(transaction);
            return Task.CompletedTask;
        }
    }
}
