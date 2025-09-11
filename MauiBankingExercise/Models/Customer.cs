using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Collections.Generic;

namespace MauiBankingExercise.Models
{
    public class Customer
    {
        [PrimaryKey, AutoIncrement]
        public int CustomerId { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string PhysicalAddress { get; set; } = string.Empty;
        public string IdentityNumber { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<Account> Accounts { get; set; } = new List<Account>();

        [Ignore]
        public string FullName => $"{FirstName} {LastName}";
    }
}