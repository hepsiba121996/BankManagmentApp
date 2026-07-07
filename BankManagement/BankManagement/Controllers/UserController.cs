using BankManagement.DTOs;
using BankManagement.IServices;
using BankManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;

        }
        [HttpGet("AllUsers")]
        public async Task<IActionResult>getallusers()
        {
            var result = await _userService.GetallUsersAsync();
            return Ok(result);
        }
        [HttpGet("Userid")]
        public async Task<IActionResult>getuserid(int id)
        {
            var result=await _userService.GetUserIdAsync(id);
            return Ok("deleteted succusfully");
        }
        [HttpPut("UpdateUser/{id}")]
        public async Task<IActionResult>Upadeteuesr(int id,User user)
        {
            var result = await _userService.UpdateUserAsync(id,user);
            return Ok(result);
        }

        [HttpDelete("DeleteUser")]
        public async Task<IActionResult>Removeuser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            return Ok(result);
        }
    }
}
