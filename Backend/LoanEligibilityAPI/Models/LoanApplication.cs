using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanEligibilityAPI.Models
{
    public class LoanApplication
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [Range(1000, 100000000)]
        public decimal LoanAmount { get; set; }

        [Required]
        [Range(0.01, 100)]
        public decimal InterestRate { get; set; }

        [Required]
        [Range(1, 360)]
        public int TenureMonths { get; set; }

        public decimal EMI { get; set; }

        public decimal EMIToIncomeRatio { get; set; }

        [StringLength(20)]
        public string EligibilityStatus { get; set; } = string.Empty;

        [StringLength(20)]
        public string RiskLevel { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }
    }
}
