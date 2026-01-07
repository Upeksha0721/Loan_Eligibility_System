using LoanEligibilityAPI.Data;
using LoanEligibilityAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LoanEligibilityAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            var customerIdParam = new SqlParameter("@CustomerId", customerId);
            
            var customers = await _context.Customers
                .FromSqlRaw("EXEC SP_GetCustomer @CustomerId", customerIdParam)
                .ToListAsync();

            return customers.FirstOrDefault();
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers
                .FromSqlRaw("EXEC SP_GetAllCustomers")
                .ToListAsync();
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            var parameters = new[]
            {
                new SqlParameter("@FirstName", customer.FirstName),
                new SqlParameter("@LastName", customer.LastName),
                new SqlParameter("@Email", customer.Email),
                new SqlParameter("@Phone", customer.Phone),
                new SqlParameter("@MonthlyIncome", customer.MonthlyIncome)
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC SP_CreateCustomer @FirstName, @LastName, @Email, @Phone, @MonthlyIncome",
                parameters);

            // Retrieve the newly created customer
            var createdCustomer = await _context.Customers
                .Where(c => c.Email == customer.Email)
                .OrderByDescending(c => c.CustomerId)
                .FirstOrDefaultAsync();

            return createdCustomer ?? customer;
        }

        public async Task<Customer?> UpdateCustomerAsync(int customerId, Customer customer)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@FirstName", customer.FirstName),
                new SqlParameter("@LastName", customer.LastName),
                new SqlParameter("@Email", customer.Email),
                new SqlParameter("@Phone", customer.Phone),
                new SqlParameter("@MonthlyIncome", customer.MonthlyIncome)
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC SP_UpdateCustomer @CustomerId, @FirstName, @LastName, @Email, @Phone, @MonthlyIncome",
                parameters);

            return await GetCustomerByIdAsync(customerId);
        }

        public async Task<bool> DeleteCustomerAsync(int customerId)
        {
            var customerIdParam = new SqlParameter("@CustomerId", customerId);
            
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC SP_DeleteCustomer @CustomerId",
                customerIdParam);

            return true;
        }
    }
}
