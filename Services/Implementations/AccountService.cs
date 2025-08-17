using BankWebAPI.Data;
using BankWebAPI.Data.Entities;
using BankWebAPI.Models.DTO;

namespace BankWebAPI.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _database;
        public AccountService(ApplicationDbContext database)
        {
            _database = database;
        }
        public IList<Account> GetAccounts()
        {
            return _database.Accounts.ToList();
        }
        public Account? GetAccountById(int accountId)
        {
            return _database.Accounts.Find(accountId);
        }
        public Account CreateAccount(AccountDto accountDto)
        {
            Account account = new Account()
            {
                UserId = accountDto.UserId
            };
            _database.Accounts.Add(account);
            _database.SaveChanges();
            return account;
        }
        public void UpdateAccount(Account account)
        {
            _database.Accounts.Update(account);
            _database.SaveChanges();
        }
        public bool DeleteAccount(int accountId)
        {
            Account? account = GetAccountById(accountId);
            if (account == null)
            {
                return false;
            }
            DeleteAccount(account);
            return true;
        }
        public void DeleteAccount(Account account)
        {
            _database.Accounts.Remove(account);
            _database.SaveChanges();
        }
    }
}
