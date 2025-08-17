using BankWebAPI.Data;
using BankWebAPI.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BankWebAPI.Controllers
{
    [ApiController]
    [Route("/api/v1/accounts")]
    public class AccountController : ControllerBase
    {
        private readonly ApplicationDbContext _database;
        public AccountController(ApplicationDbContext database)
        {
            _database = database;
        }
        [HttpGet]
        public IList<Account> GetAccounts()
        {
            return _database.Accounts.ToList();
        }
        [HttpGet("{id:int}")]
        public IActionResult GetAccountById([FromRoute] int id)
        {
            Account? account = _database.Accounts.Find(id);
            if (account == null)
            {
                return NotFound();
            }
            return Ok(account);
        }
    }
}
