using BankManagement.Models;
namespace BankManagement.IServices
{
    public interface ILoanService
    {
        Task<List<Loan>> AllLoanAsync();
        Task<Loan> LoanIdAsync(int id);
        Task<Loan> AddLoanAsync(Loan loan);
        Task<Loan> UpdateLoanAsync(int id, Loan loan);
        Task<Loan> RemoveLoanAsync(int id);
    }
}
