using BankManagement.IServices;
using BankManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAcountService _acountService;
        public AccountController(IAcountService acountService)
        {
            _acountService = acountService;
        }
        [HttpGet("AllAccounts")]
        public async Task<IActionResult> GetAllAccounts()
        {
            var result=await _acountService.AllAccountsAsync();
            return Ok(result);
        }
        [HttpGet("AccountId")]
        public async Task<IActionResult> GetAcountId(int id)
        {
            var result= await _acountService.GetAccountIdAsync(id);
            return Ok(result);
        }
        [HttpPost("CreateAcount")]
        public async Task<IActionResult> AddAcount(Account account)
        {
            var result=await _acountService.AddAccountAsync(account);
            return Ok(result);
        }
        [HttpPut("EditAcount")]
        public async Task<IActionResult> updateacount(int id,Account account)
        {
            var result=await _acountService.UpdateAccountAsync(id,account);
            return Ok(result);
        }
        [HttpDelete("deleteaccount")]
        public async Task<IActionResult> RemoveAcount(int id)
        {
            var result=await _acountService.DeleteAccountAsync(id);
            return Ok(result);
        }
    }
}
