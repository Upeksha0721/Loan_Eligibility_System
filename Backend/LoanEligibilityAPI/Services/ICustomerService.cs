using LoanEligibilityAPI.Models;

namespace LoanEligibilityAPI.Services
{
    public interface ICustomerService
    {
        Task<Customer?> GetCustomerByIdAsync(int customerId);
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer?> UpdateCustomerAsync(int customerId, Customer customer);
        Task<bool> DeleteCustomerAsync(int customerId);
    }
}
