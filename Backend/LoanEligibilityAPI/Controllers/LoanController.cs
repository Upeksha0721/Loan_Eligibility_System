using LoanEligibilityAPI.Models;
using LoanEligibilityAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoanEligibilityAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;
        private readonly ILogger<LoanController> _logger;

        public LoanController(ILoanService loanService, ILogger<LoanController> logger)
        {
            _loanService = loanService;
            _logger = logger;
        }

        /// <summary>
        /// Calculate loan eligibility and EMI
        /// </summary>
        /// <param name="request">Loan details</param>
        /// <returns>Loan eligibility response</returns>
        [HttpPost("calculate")]
        [ProducesResponseType(typeof(LoanResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<LoanResponse> CalculateLoan([FromBody] LoanRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = _loanService.CalculateLoanEligibility(request);
                
                _logger.LogInformation(
                    "Loan calculation completed. EMI: {EMI}, Status: {Status}, Risk: {Risk}",
                    response.EMI, response.EligibilityStatus, response.RiskLevel);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating loan eligibility");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }

        /// <summary>
        /// Calculate EMI only
        /// </summary>
        [HttpGet("calculate-emi")]
        [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
        public ActionResult<decimal> CalculateEMI(
            [FromQuery] decimal loanAmount,
            [FromQuery] decimal interestRate,
            [FromQuery] int tenureMonths)
        {
            try
            {
                var emi = _loanService.CalculateEMI(loanAmount, interestRate, tenureMonths);
                return Ok(new { emi = emi });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating EMI");
                return StatusCode(500, new { message = "An error occurred while calculating EMI." });
            }
        }
    }
}
