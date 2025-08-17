using System.ComponentModel.DataAnnotations;

namespace BankWebAPI.Data.Entities
{
    public class User
    {
        public int Id { get; set; }

        [MaxLength(64)]
        public required string FirstName { get; set; }

        [MaxLength(128)]
        public required string LastName { get; set; }

        public IList<Account> Accounts { get; set; } = new List<Account>();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
