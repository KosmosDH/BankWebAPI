using Microsoft.EntityFrameworkCore;

namespace BankWebAPI.Data.Entities
{
    public class Account
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        [Precision(16, 2)]
        public decimal Balance { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
