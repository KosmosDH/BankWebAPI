using BankWebAPI.Data;
using BankWebAPI.Data.Entities;
using BankWebAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankWebAPI.Controllers
{
    [ApiController]
    [Route("/api/v1/users")]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _database;

        public UserController(ApplicationDbContext database)
        {
            _database = database;
        }

        [HttpGet]
        public IList<User> GetUsers()
        {
            return _database.Users.ToList();
        }

        [HttpGet("{id:int}")]
        public IActionResult GetUserById([FromRoute] int id)
        {
            User? user = _database.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        [HttpGet("{id:int}/accounts")]
        public IActionResult GetUserAccounts([FromRoute] int id)
        {
            User? user = _database.Users.Include(u => u.Accounts).FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user.Accounts);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] UserDto userDto)
        {
            User user = new User()
            {
                FirstName = userDto.FirstName!,
                LastName = userDto.LastName!,
            };

            _database.Users.Add(user);

            try
            {
                _database.SaveChanges();
            }
            catch (Exception exception) when (exception is DbUpdateException or DbUpdateConcurrencyException)
            {
                return Problem(
                    title: "Failed to create new user",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return Ok(user);
        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            User? user = _database.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            _database.Users.Remove(user);
            try
            {
                _database.SaveChanges();
            }
            catch (Exception exception) when (exception is DbUpdateException or DbUpdateConcurrencyException)
            {
                return Problem(
                    title: $"Failed to delete user with id {id}",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
            return Ok();
        }


        [HttpPut("{id:int}")]
        public IActionResult UpdateUser([FromRoute] int id, [FromBody] UserDto userDto)
        {
            User? user = _database.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            user.FirstName = userDto.FirstName!;
            user.LastName = userDto.LastName!;
            try
            {
                _database.SaveChanges();
            }
            catch (Exception exception) when (exception is DbUpdateException or DbUpdateConcurrencyException)
            {
                return Problem(
                    title: "Failed to update user",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
            return Ok();
        }
    }
}
