using BankWebAPI.Data;
using BankWebAPI.Data.Entities;
using BankWebAPI.Models.DTO;

namespace BankWebAPI.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _database;
        public UserService(ApplicationDbContext database)
        {
            _database = database;
        }
        public IList<User> GetUsers()
        {
            return _database.Users.ToList();
        }
        public User? GetUserById(int userId)
        {
            return _database.Users.Find(userId);
        }
        public User CreateUser(UserDto userDto)
        {
            User user = new()
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                CreatedAt = DateTime.UtcNow
            };
            _database.Users.Add(user);
            _database.SaveChanges();
            return user;
        }
        public void UpdateUser(User user)
        {
            _database.Users.Update(user);
            _database.SaveChanges();
        }
        public bool DeleteUser(int userId)
        {
            User? user = GetUserById(userId);
            if (user == null) return false;
            DeleteUser(user);
            return true;
        }
        public void DeleteUser(User user)
        {
            _database.Users.Remove(user);
            _database.SaveChanges();
        }
    }
}
