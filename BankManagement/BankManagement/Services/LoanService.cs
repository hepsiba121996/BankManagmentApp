using BankManagement.IServices;
using BankManagement.Models;
using BankManagement.MyDbcontext;
using Microsoft.EntityFrameworkCore;
namespace BankManagement.Services
{
    public class LoanService:ILoanService
    {
        private readonly BankDbContext _dbContext;
        public LoanService(BankDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Loan>> AllLoanAsync()
        {
            return await _dbContext.loans.Include(c => c.Customer).ToListAsync();
        }
        public async Task<Loan> LoanIdAsync(int id)
        {
            return await _dbContext.loans.Include(c => c.Customer)
                                   .FirstOrDefaultAsync(c => c.CustomerId == id);

        }
        public async Task<Loan> AddLoanAsync(Loan loan)
        {
            await _dbContext.loans.AddAsync(loan);
            await _dbContext.SaveChangesAsync();
            return loan;

        }
        public async Task<Loan> UpdateLoanAsync(int id,Loan loan)
        {
          var result= await _dbContext.loans.FindAsync(id);
            if(result == null)
            {
                Console.WriteLine("Not Found");
            }
            result.CustomerId=loan.CustomerId;
            result.LoanType=loan.LoanType;
            result.Amount=loan.Amount;
            result.InterestRate=loan.InterestRate;
            result.TenureMonths=loan.TenureMonths;
            result.LoanStatus=loan.LoanStatus;
            result.AppliedDate=loan.AppliedDate;
            result.ApprovedDate=loan.ApprovedDate;
            await _dbContext.SaveChangesAsync();
            return loan;

        }
        public async Task<Loan> RemoveLoanAsync(int id)
        {
           var result= await _dbContext.loans.FindAsync(id);
            if( result == null)
            {
                Console.WriteLine("Nor Found");
            }
             _dbContext.loans.Remove(result);
            await _dbContext.SaveChangesAsync();
            return result;
        }
    }
    
}
