using SQLite;
using SQLiteNetExtensions.Attributes;
using System;

namespace MauiBankingExercise.Models
{
    public class Transaction
    {
        [PrimaryKey, AutoIncrement]
        public int TransactionId { get; set; }

        [ForeignKey(typeof(Account))]
        public int AccountId { get; set; }

        [ForeignKey(typeof(TransactionType))]
        public int TransactionTypeId { get; set; }

        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;

        [ManyToOne]
        public Account Account { get; set; } = new Account();

        [ManyToOne]
        public TransactionType TransactionType { get; set; } = new TransactionType();
    }
}