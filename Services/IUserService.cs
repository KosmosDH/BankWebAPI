using BankWebAPI.Data.Entities;
using BankWebAPI.Models.DTO;

namespace BankWebAPI.Services
{
    public interface IUserService
    {
        IList<User> GetUsers();
        User? GetUserById(int userId);
        User CreateUser(UserDto userDto);
        void UpdateUser(User user);
        bool DeleteUser(int userId);
        void DeleteUser(User user);
    }
}
