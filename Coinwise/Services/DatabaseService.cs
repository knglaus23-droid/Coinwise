using Coinwise.Models;
using SQLite;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Coinwise.Services
{
    public class DatabaseService
    {
        private static DatabaseService _instance;
        public static DatabaseService Instance => _instance ??= new DatabaseService();

        private SQLiteAsyncConnection _database;

        private DatabaseService()
        {
            var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "coinwise.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            _database.CreateTableAsync<User>().Wait();
            _database.CreateTableAsync<Transaction>().Wait();
        }
        public Task<User> GetUserAsync(string email) =>
            _database.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();

        public Task<int> AddUserAsync(User user) =>
            _database.InsertAsync(user);
        public Task<int> AddTransaction(Transaction transaction) =>
            _database.InsertAsync(transaction);

        public Task<List<Transaction>> GetTransactionsAsync() =>
            _database.Table<Transaction>().ToListAsync();
    }
}
