using BankWebAPI.Data.Entities;
using BankWebAPI.Models.DTO;

namespace BankWebAPI.Services
{
    public interface IAccountService
    {
        IList<Account> GetAccounts();
        Account? GetAccountById(int accountId);
        Account CreateAccount(AccountDto accountDto);
        void UpdateAccount(Account account);
        bool DeleteAccount(int accountId);
        void DeleteAccount(Account account);
    }
}
