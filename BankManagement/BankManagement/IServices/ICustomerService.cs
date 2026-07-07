using BankManagement.Models;

namespace BankManagement.IServices
{
    public interface ICustomerService
    {
        Task<List<Customer>> AllCusteomerAsync();
        Task<Customer> CustomerIdAsync(int id);
        Task<Customer> addcusomerasync(Customer customer);
        Task<Customer> updatecusomerAsync(int  id, Customer customer);
        Task<Customer> deletecusomerAsync(int id);
    }
}
