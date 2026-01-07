namespace LoanEligibilityAPI.Models
{
    public class LoanResponse
    {
        public decimal EMI { get; set; }
        
        public decimal EMIToIncomeRatio { get; set; }
        
        public string EligibilityStatus { get; set; } = string.Empty;
        
        public string RiskLevel { get; set; } = string.Empty;
        
        public string Message { get; set; } = string.Empty;
        
        public LoanRequest? RequestDetails { get; set; }
    }
}
