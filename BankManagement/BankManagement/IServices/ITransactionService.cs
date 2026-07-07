
using BankManagement.Models;

namespace BankManagement.IServices
{
    public interface ITransactionService
    {
        Task<List<Transaction>> AllTrasactionAsync();
        Task<Transaction> TrascationIdAsync(int id);
        Task<Transaction> AddTrasactionAsyn(Transaction transaction);
        Task<Transaction> UpdatetransactionAsync(int id, Transaction transaction);
        Task<Transaction> deletetrasactionAsync(int id);
    }
}
