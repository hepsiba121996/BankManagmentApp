using BankManagement.IServices;
using BankManagement.Models;
using BankManagement.MyDbcontext;
using Microsoft.EntityFrameworkCore;

namespace BankManagement.Services
{
    public class Customerservice : ICustomerService
    {
        private readonly BankDbContext _bankDbContext;
        public Customerservice(BankDbContext bankDbContext)
        {
            _bankDbContext = bankDbContext;
        }
        public async Task<List<Customer>> AllCusteomerAsync()
        {
            var result = await _bankDbContext.customers.Include(a => a.Accounts).Include(l => l.Loans).ToListAsync();
            return result;
        }
        public async Task<Customer> CustomerIdAsync(int id)
        {
            return await _bankDbContext.customers
                  .Include(a => a.Accounts)
                  .Include(l => l.Loans)
                  .FirstOrDefaultAsync(c => c.CustomerId == id);
        }
        public async Task<Customer> addcusomerasync(Customer customer)
        {
            await _bankDbContext.customers.AddAsync(customer);
            await _bankDbContext.SaveChangesAsync();
            return customer;
        }
        public async Task<Customer> updatecusomerAsync(int id, Customer customer)
        {
            var result= await _bankDbContext.customers
                  .Include(a => a.Accounts)
                  .Include(l => l.Loans)
                  .FirstOrDefaultAsync(c => c.CustomerId == id);
        
       
            if (result == null)
            {
                Console.WriteLine("Customer not found");
            }
            result.FirstName= customer.FirstName;
            result.LastName= customer.LastName;
            result.Email= customer.Email;
            result.MobileNo= customer.MobileNo;
            result.Address= customer.Address;
            //result.Accounts= customer.Accounts;
            //result.Loans= customer.Loans;
            await _bankDbContext.SaveChangesAsync();
            return result;
        }
        public async Task<Customer> deletecusomerAsync(int id)
        {
            var result = await _bankDbContext.customers.FindAsync(id);
            if (result == null)
            {
                Console.WriteLine("cutomer not found");
            }
             _bankDbContext.customers.Remove(result);
            await _bankDbContext.SaveChangesAsync();
            return result;
        }
    }
}
