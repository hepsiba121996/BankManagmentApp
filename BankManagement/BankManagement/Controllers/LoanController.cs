using BankManagement.IServices;
using BankManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;
        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }
        [HttpGet("GetallLoan")]
        public async Task<IActionResult> GetAllLoans()
        {
            var result= await _loanService.AllLoanAsync();
            return Ok(result);
        }
        [HttpGet("GetLoanId")]
        public async Task<IActionResult> Getloanid(int id)
        {
            var result=await _loanService.LoanIdAsync(id);
            return Ok(result);
        }
        [HttpPost("AddLoan")]
        public async Task<IActionResult> Addloan(Loan loan)
        {
            var result=await _loanService.AddLoanAsync(loan);
            return Ok(result);
        }
        [HttpPut("UpdateLoan")]
        public async Task<IActionResult>ModifyLoan(int id,Loan loan)
        {
            var result=await _loanService.UpdateLoanAsync(id,loan);
            return Ok(result);
        }
        [HttpDelete("Deleteloan")]
        public async Task<IActionResult>removeloan(int id)
        {
            var result=await _loanService.RemoveLoanAsync(id);
            return Ok(result);
        }
    }
}
