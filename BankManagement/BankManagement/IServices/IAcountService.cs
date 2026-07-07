using BankManagement.Models;

namespace BankManagement.IServices
{
    public interface IAcountService
    {
        Task<List<Account>> AllAccountsAsync();
        Task<Account> GetAccountIdAsync(int id);
        Task<Account> AddAccountAsync(Account account);
        Task<Account> UpdateAccountAsync(int id, Account account);
        Task<Account> DeleteAccountAsync(int id);
    }
}
