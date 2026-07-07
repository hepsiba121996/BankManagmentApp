using BankManagement.IServices;
using BankManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace BankManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpGet("AllCustomers")]
        public async Task<IActionResult> GetallCustomers()
        {
            var result=await _customerService.AllCusteomerAsync();
            return Ok(result);
        }
        [HttpGet("CustomerId")]
        public async Task<IActionResult>GetCustomerId(int id)
        {
            var result= await _customerService.CustomerIdAsync(id);
            return Ok(result);
        }
        [HttpPost("AddCustomer")]
        public async Task<IActionResult>AddCustomer(Customer customer)
        {
            var result = await _customerService.addcusomerasync(customer);
            return Ok(result);
        }
        [HttpPut("UpdateCustomer")]
        public async Task<IActionResult> EditCustomer(int id, Customer customer)
        {
            var result = await _customerService.updatecusomerAsync(id, customer);
            if (result == null)
            {
                return NotFound("Customer not found");
            }
            return Ok(result);
        }
        [HttpDelete("DleteCustomer")]
        public async Task<IActionResult>removeCustomer(int id)
        {
            var result = await _customerService.deletecusomerAsync(id);
            return Ok(result);
        }


    }
}
