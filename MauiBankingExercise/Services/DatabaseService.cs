using System;
using System.IO;
using System.Threading.Tasks;
using MauiBankingExercise.Models;
using SQLite;
using SQLiteNetExtensions.Extensions;
using SQLiteNetExtensionsAsync.Extensions;
using Microsoft.Maui.Storage;

namespace MauiBankingExercise.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        public async Task InitAsync()
        {
            if (_database is not null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "Banking.db");

            if (File.Exists(databasePath))
                File.Delete(databasePath);

            _database = new SQLiteAsyncConnection(databasePath);

            // Ensure required tables exist (these await calls stop the CS1998 warning)
            await _database.CreateTableAsync<TransactionType>();
            await _database.CreateTableAsync<Customer>();
            await _database.CreateTableAsync<Account>();
            await _database.CreateTableAsync<Transaction>();

            // Run the seeder on a background thread to avoid blocking the caller
            await Task.Run(() =>
            {
                using var syncDb = new SQLiteConnection(databasePath);
                BankingSeeder.Seed(syncDb);
                syncDb.Close();
            });
        }

        public async Task<List<Customer>> GetCustomersAsync()
        {
            await InitAsync();
            return await _database!.GetAllWithChildrenAsync<Customer>();
        }

        public async Task<Customer> GetCustomerAsync(int customerId)
        {
            await InitAsync();
            return await _database!.GetWithChildrenAsync<Customer>(customerId);
        }

        public async Task<List<Account>> GetAccountsAsync(int customerId)
        {
            await InitAsync();
            return await _database!.Table<Account>()
                .Where(a => a.CustomerId == customerId && a.IsActive)
                .ToListAsync();
        }

        public async Task<Account> GetAccountAsync(int accountId)
        {
            await InitAsync();
            return await _database!.GetAsync<Account>(accountId);
        }

        public async Task<List<Transaction>> GetTransactionsAsync(int accountId)
        {
            await InitAsync();
            var transactions = await _database!.Table<Transaction>()
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            foreach (var transaction in transactions)
            {
                transaction.TransactionType = await _database.GetAsync<TransactionType>(transaction.TransactionTypeId);
            }

            return transactions;
        }

        public async Task<bool> CreateTransactionAsync(int accountId, decimal amount, string transactionType)
        {
            await InitAsync();

            try
            {
                var account = await GetAccountAsync(accountId);
                if (account == null) return false;

                var transactionTypeEntity = await _database!.Table<TransactionType>()
                    .FirstOrDefaultAsync(tt => tt.Name == transactionType);

                if (transactionTypeEntity == null) return false;

                if (transactionType == "Withdrawal" && account.AccountBalance < amount)
                    return false;

                if (transactionType == "Deposit")
                    account.AccountBalance += amount;
                else if (transactionType == "Withdrawal")
                    account.AccountBalance -= amount;

                var transaction = new Transaction
                {
                    AccountId = accountId,
                    Amount = amount,
                    TransactionTypeId = transactionTypeEntity.TransactionTypeId,
                    TransactionDate = DateTime.Now,
                    Description = $"{transactionType} transaction"
                };

                await _database.UpdateAsync(account);
                await _database.InsertAsync(transaction);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}