using BankManagement.DTOs;
using BankManagement.IServices;
using BankManagement.Models;
using BankManagement.MyDbcontext;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace BankManagement.Services
{
    public class UserService:IUserService
    {
        private readonly BankDbContext _bankDbContext;
        
        public UserService(BankDbContext bankDbContext)
        {
            _bankDbContext = bankDbContext;
            
        }
        public async Task<List<User>> GetallUsersAsync()
        {
            return await _bankDbContext.users.Include(u => u.Role).ToListAsync();
           
        }
        public async Task<User> GetUserIdAsync(int id)
        {
            var result = await _bankDbContext.users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
            if(result==null)
            {
                Console.WriteLine("Employee not found");
            }
            return result;
        }
        public async Task<User> UpdateUserAsync(int id,User user)
        {
            var result = await _bankDbContext.users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id);
            if (result == null)
            {
                Console.WriteLine("Employee not found");
            }
          
            
                result.UserName = user.UserName;
                result.Password = user.Password;
                result.Email = user.Email;
                result.MobileNo = user.MobileNo;
                result.RoleId = user.RoleId;
           
            await _bankDbContext.SaveChangesAsync();
            // Reload the role if RoleId changed
            result.Role = await _bankDbContext.roles
                           .FirstOrDefaultAsync(r => r.RoleId == result.RoleId);

            return result;
        }

       public async Task<User> DeleteUserAsync(int id)
        {
            var result = await _bankDbContext.users.FindAsync(id);
            if (result == null)
            {
                Console.WriteLine("EMployee not found");
            }
            _bankDbContext.users.Remove(result);
            await _bankDbContext.SaveChangesAsync();
            return result;
        }


    }
}
