using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Collections.Generic;


namespace MauiBankingExercise.Models
{

    public class Bank
    {
        [PrimaryKey, AutoIncrement]
        public int BankId { get; set; }

        public string BankName { get; set; } = string.Empty;
        public string BankAddress { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string ContactPhoneNumber { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string OperatingHours { get; set; } = string.Empty;

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<Customer> Customers { get; set; } = new List<Customer>();
    }
}
