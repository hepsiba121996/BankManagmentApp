using BankManagement.Models;

namespace BankManagement.IServices
{
    public interface IRoleServices
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<Role> GetRoleIdAsync(int id);
        Task<Role> AddRoleAsync(Role role);
        Task<Role> UpdateRoleAsync(int id,Role role);
        Task<Role> DeleteRoleAsync(int id);
    }
}
