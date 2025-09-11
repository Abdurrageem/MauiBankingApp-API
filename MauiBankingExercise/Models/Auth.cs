using SQLite;
using SQLiteNetExtensions.Attributes;


namespace MauiBankingExercise.Models
{

    public class Auth
    {
        [PrimaryKey, AutoIncrement]
        public int AuthId { get; set; }

        [ForeignKey(typeof(Customer))]
        public int CustomerId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        [ForeignKey(typeof(AuthType))]
        public int AuthTypeId { get; set; }

        [ManyToOne]
        public Customer Customer { get; set; } = new Customer();

        [ManyToOne]
        public AuthType AuthType { get; set; } = new AuthType();
    }
}
