using BankManagement.IServices;
using BankManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }
        [HttpGet("GetAllTransactions")]
        public async Task<IActionResult> GetallTrsn()
        {
            var result = await _transactionService.AllTrasactionAsync();
            return Ok(result);
        }
        [HttpGet("GetTransactionsId")]
        public async Task<IActionResult> GetTranId(int id)
        {
            var result=await _transactionService.TrascationIdAsync(id);
            return Ok(result);
        }
        [HttpPost("AddTransaction")]
        public async Task<IActionResult> Addtran(Transaction transaction)
        {
            var result=await _transactionService.AddTrasactionAsyn(transaction);
            return Ok(result);
        }
        [HttpPut("UpdateTransaction")]
        public async Task<IActionResult> EditTran(int id,Transaction transaction)
        {
            var result=await _transactionService.UpdatetransactionAsync(id, transaction);
            return Ok(result);
        }
        [HttpDelete("Deletetransaction")]
        public async Task<IActionResult> DeleteTran(int id)
        {
            var result = await _transactionService.deletetrasactionAsync(id);
            return Ok(result);
        }
    }
}
