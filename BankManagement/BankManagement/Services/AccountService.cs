using BankManagement.IServices;
using BankManagement.Models;
using BankManagement.MyDbcontext;
using Microsoft.EntityFrameworkCore;
namespace BankManagement.Services
{
    public class AccountService:IAcountService
    {
        private readonly BankDbContext _dbContext;
        public AccountService(BankDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Account>> AllAccountsAsync()
        {
            var allac = await _dbContext.accounts.Include(c => c.customer).ToListAsync();
            return allac;
        }
        public async Task<Account> GetAccountIdAsync(int id)
        {
            var result = await _dbContext.accounts.Include(c => c.customer)
                .FirstOrDefaultAsync(a => a.AccountId == id);
            return result;
        }
        public async Task<Account> AddAccountAsync(Account account)
        {
            await _dbContext.accounts.AddAsync(account);
            await _dbContext.SaveChangesAsync();
            return account;
        }
        public async Task<Account> UpdateAccountAsync(int id, Account account)
        {
            var result = await _dbContext.accounts.Include(c => c.customer)
                                 .FirstOrDefaultAsync(a => a.AccountId == id);
            if (account == null)
            {
                Console.WriteLine("Account not found");
            }
            result.AccuntNumber = account.AccuntNumber;
            result.AccountType = account.AccountType;
            result.Balance = account.Balance;
            result.CustomerId = account.CustomerId;
            await _dbContext.SaveChangesAsync();
            result.customer = await _dbContext.customers
                .FirstOrDefaultAsync(c => c.CustomerId == result.CustomerId);

            return result;
        }

        public async Task<Account> DeleteAccountAsync(int id)
        {
            var result = await _dbContext.accounts.FindAsync(id);
            if (result == null)
            {
                Console.WriteLine("Account Not Found");
            }
            _dbContext.accounts.Remove(result);
            await _dbContext.SaveChangesAsync();
            return result;
        }



    }
}
