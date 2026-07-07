using BankManagement.IServices;
using BankManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleServices _roleServices;
        public RoleController(IRoleServices roleServices)
        {
            _roleServices = roleServices;
        }
        [HttpGet("AllRoles")]
        public async Task<IActionResult> Getrole()
        {
            var result = await _roleServices.GetAllRolesAsync();
            return Ok(result);
        }
        [HttpGet("RoleId")]
        public async Task<IActionResult> GetRoleId(int id)
        {
            var result=await _roleServices.GetRoleIdAsync(id);
            return Ok(result);
        }
        [HttpPost("addRole")]
        public async Task<IActionResult> addrole(Role role)
        {
            var result=await _roleServices.AddRoleAsync(role);
            return Ok(result);
        }
        [HttpPut("updaterole")]
        public async Task<IActionResult>editrole (int id,Role role)
        {
            var result=await _roleServices.UpdateRoleAsync(id,role);
            return Ok(result);
        }
        [HttpDelete("deleterole")]
        public async Task<IActionResult>removeRole(int id)
        {
            var result=await _roleServices.DeleteRoleAsync(id);
            return Ok(result);
        }

    }
}
