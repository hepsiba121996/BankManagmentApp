using BankManagement.IServices;
using BankManagement.MyDbcontext;
using Microsoft.EntityFrameworkCore;
using BankManagement.Models;


namespace BankManagement.Services
{
    public class TransactionService: ITransactionService
    {
        private readonly BankDbContext _dbContext;
        public TransactionService(BankDbContext dbContext)
        {
            _dbContext= dbContext;
        }
        public async Task<List<Transaction>> AllTrasactionAsync()
        {
            return await _dbContext.transactions
                         .Include(a => a.Account)
                         .ThenInclude(a => a.customer)
                         .ToListAsync();
        }
        public async Task<Transaction> TrascationIdAsync(int id)
        {

            return await _dbContext.transactions.Include(a => a.Account)
                .ThenInclude(a => a.customer)

                .FirstOrDefaultAsync(t => t.TransactionId == id);
        }
        public async Task<Transaction> AddTrasactionAsyn(Transaction transaction)
        {
           await _dbContext.transactions.AddAsync(transaction);
            await _dbContext.SaveChangesAsync();
            return transaction;
        }
        public async Task<Transaction> UpdatetransactionAsync(int id,Transaction transaction)
        {
            var result = await _dbContext.transactions.FindAsync(id);
            if(result == null)
            {
                Console.WriteLine("Not Found");
            }
            result.AccountId= transaction.AccountId;
            result.TransactionType= transaction.TransactionType;
            result.Amount= transaction.Amount;
            result.Description= transaction.Description;
            result.TransactionDate= transaction.TransactionDate;
            await _dbContext.SaveChangesAsync();
            return result;
        }
        public async Task<Transaction> deletetrasactionAsync(int id)
        {
            var result= await _dbContext.transactions.FindAsync( id);
            if(result == null)
            {
                Console.WriteLine("Not Found");

            }
             _dbContext.transactions.Remove(result);
            await _dbContext.SaveChangesAsync();
            return result;
        }
    }
}
