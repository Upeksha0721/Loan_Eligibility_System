using System.ComponentModel.DataAnnotations;

namespace LoanEligibilityAPI.Models
{
    public class LoanRequest
    {
        [Required(ErrorMessage = "Loan amount is required")]
        [Range(1000, 100000000, ErrorMessage = "Loan amount must be between 1,000 and 100,000,000")]
        public decimal LoanAmount { get; set; }

        [Required(ErrorMessage = "Interest rate is required")]
        [Range(0.01, 100, ErrorMessage = "Interest rate must be between 0.01% and 100%")]
        public decimal InterestRate { get; set; }

        [Required(ErrorMessage = "Tenure is required")]
        [Range(1, 360, ErrorMessage = "Tenure must be between 1 and 360 months")]
        public int TenureMonths { get; set; }

        [Required(ErrorMessage = "Monthly income is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Monthly income must be greater than 0")]
        public decimal MonthlyIncome { get; set; }

        public int? CustomerId { get; set; }
    }
}
