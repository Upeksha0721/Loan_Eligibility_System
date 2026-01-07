using LoanEligibilityAPI.Models;

namespace LoanEligibilityAPI.Services
{
    public interface ILoanService
    {
        LoanResponse CalculateLoanEligibility(LoanRequest request);
        decimal CalculateEMI(decimal loanAmount, decimal annualInterestRate, int tenureMonths);
    }
}
