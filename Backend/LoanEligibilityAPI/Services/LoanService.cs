using LoanEligibilityAPI.Models;

namespace LoanEligibilityAPI.Services
{
    public class LoanService : ILoanService
    {
        public LoanResponse CalculateLoanEligibility(LoanRequest request)
        {
            var response = new LoanResponse
            {
                RequestDetails = request
            };

            // Calculate EMI
            response.EMI = CalculateEMI(request.LoanAmount, request.InterestRate, request.TenureMonths);

            // Calculate EMI to Income Ratio
            response.EMIToIncomeRatio = (response.EMI / request.MonthlyIncome) * 100;

            // Determine Risk Level and Eligibility
            if (response.EMIToIncomeRatio <= 30)
            {
                response.RiskLevel = "Low Risk";
                response.EligibilityStatus = "Eligible";
                response.Message = "Congratulations! Your loan application is approved with low risk.";
            }
            else if (response.EMIToIncomeRatio <= 40)
            {
                response.RiskLevel = "Medium Risk";
                response.EligibilityStatus = "Eligible";
                response.Message = "Your loan application is approved with medium risk. Please ensure timely payments.";
            }
            else
            {
                response.RiskLevel = "High Risk";
                response.EligibilityStatus = "Not Eligible";
                response.Message = "Sorry, your loan application cannot be approved. EMI exceeds 40% of your monthly income.";
            }

            return response;
        }

        public decimal CalculateEMI(decimal loanAmount, decimal annualInterestRate, int tenureMonths)
        {
            // Convert annual interest rate to monthly and decimal
            decimal monthlyInterestRate = (annualInterestRate / 12) / 100;

            if (monthlyInterestRate == 0)
            {
                // If interest rate is 0, EMI is simply loan amount divided by tenure
                return loanAmount / tenureMonths;
            }

            // EMI Formula: P * r * (1 + r)^n / ((1 + r)^n - 1)
            // Where: P = Loan Amount, r = Monthly Interest Rate, n = Tenure in Months
            
            decimal onePlusR = 1 + monthlyInterestRate;
            double power = Math.Pow((double)onePlusR, tenureMonths);
            
            decimal emi = loanAmount * monthlyInterestRate * (decimal)power / ((decimal)power - 1);

            return Math.Round(emi, 2);
        }
    }
}
