using BankManagement.DTOs;
using BankManagement.Models;

namespace BankManagement.IServices
{
    public interface IUserService
    {
        Task<List<User>> GetallUsersAsync();
        Task<User>GetUserIdAsync(int  Id);
        Task<User>UpdateUserAsync(int id,User user);
        Task<User>DeleteUserAsync(int Id);
        
    }
}
