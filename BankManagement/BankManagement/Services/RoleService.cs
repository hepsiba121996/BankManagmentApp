using BankManagement.IServices;
using BankManagement.Models;
using BankManagement.MyDbcontext;
using Microsoft.EntityFrameworkCore;

namespace BankManagement.Services
{
    public class RoleService:IRoleServices
    {
        private readonly BankDbContext _bankDbContext;
        public RoleService(BankDbContext bankDbContext)
        {
            _bankDbContext = bankDbContext;
        }
        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await _bankDbContext.roles.ToListAsync();
        }
        public async Task<Role> GetRoleIdAsync(int id)
        {
            return await _bankDbContext.roles.FindAsync(id);
        }
        public async Task<Role> AddRoleAsync(Role role)
        {
            await _bankDbContext.roles.AddAsync(role);
            await _bankDbContext.SaveChangesAsync();
            return role;
        }
        public async Task<Role> UpdateRoleAsync(int id,Role role)
        {
            var result = await _bankDbContext.roles.FindAsync(id);
            if(result==null)
            {
                Console.WriteLine("Role Not found");

            }
            result.RoleName = role.RoleName;
            await _bankDbContext.SaveChangesAsync();
            return result;
        }
        public async Task<Role> DeleteRoleAsync(int id)
        {
            var result = await _bankDbContext.roles.FindAsync(id);
            if (result == null)
            {
                Console.WriteLine("role not found");
            }
            _bankDbContext.Remove(result);
            await _bankDbContext.SaveChangesAsync();
            return result;
        }
    }
}
