using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BankManagement.IServices;
using BankManagement.DTOs;

namespace BankManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authSevice;
        public AuthController(IAuthService authService)
        {
            _authSevice = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult>Register(RegisterDto registerDto)
        {
            var result=await _authSevice.Registerasync(registerDto);
            return Ok(result);
        }
        [HttpPost("login")]
        public async Task<IActionResult>Login(LoginDto loginDto)
        {
            var result = await _authSevice.Loginasync(loginDto);
            return Ok(new{
                token=result});
        }
        
       

    }
}
