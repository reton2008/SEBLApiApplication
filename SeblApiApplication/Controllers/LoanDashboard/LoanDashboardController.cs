using LoanDashboard.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SeblApiApplication.Controllers.LoanDashboard
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanDashboardController : ControllerBase
    {      
        private readonly ILoanDashBoard _loanDashboardRepository;
        public LoanDashboardController( ILoanDashBoard loanDashBoard)
        {           
            _loanDashboardRepository = loanDashBoard;
        }


        [HttpGet("loan-dashboard")]
        public async Task<IActionResult> GetLoanDashboardChart(string branchId,string transDate)
        {
            try
            {
                if (string.Equals(branchId?.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
                {
                    branchId = null;
                }

                var data =
                    await _loanDashboardRepository.GetLoanDashboardChartData(
                        branchId,
                        transDate);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        message = ex.Message
                    });
            }
        }


        [HttpGet("getTop100OverdueClients")]
        public async Task<IActionResult> GetTopOverdueClients(string? branchId,string transDate,string position)
        {
            if (string.Equals(branchId?.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                branchId = null;
            }
            //  date mandatory.
            if (string.IsNullOrWhiteSpace(transDate))
            {
                return BadRequest(new
                {
                    message = "Reporting date is required."
                });
            }

            // Validate top number.
            if (!int.TryParse(position, out int parsedPosition) || parsedPosition <= 0)
            {
                return BadRequest(new
                {
                    message = "topNo must be a positive integer."
                });
            }

            try
            {
                var data = await _loanDashboardRepository.GetTopOverdueClientsAsync(
                                                 branchId, transDate,parsedPosition.ToString());
                if (data == null || !data.Any())
                {
                    return NotFound(new
                    {
                        message = "No data found for the selected reporting date and branch."
                    });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                // Log the actual exception in production.
                return StatusCode(500, new
                {
                    message = "Failed to retrieve top overdue clients.",
                    detail = ex.Message
                });
            }
        }


        [HttpGet("getTop20BranchWithHighestOverdue")]
        public async Task<IActionResult> GetTopBranchWithHighestOverdue( string transDate, string position)
        {
            //  date mandatory.
            if (string.IsNullOrWhiteSpace(transDate))
            {
                return BadRequest(new
                {
                    message = "Reporting date is required."
                });
            }

            // Validate top number.
            if (!int.TryParse(position, out int parsedPosition) || parsedPosition <= 0)
            {
                return BadRequest(new
                {
                    message = "topNo must be a positive integer."
                });
            }

            try
            {
                var data = await _loanDashboardRepository.GetTopBranchWithHighestOverdueAsync(
                                                  transDate, parsedPosition.ToString());
                if (data == null || !data.Any())
                {
                    return NotFound(new
                    {
                        message = "No data found for the selected reporting date and branch."
                    });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                // Log the actual exception in production.
                return StatusCode(500, new
                {
                    message = "Failed to retrieve top overdue clients.",
                    detail = ex.Message
                });
            }
        }

        [HttpGet("getClientListHavingOverdue")]
        public async Task<IActionResult> GetBranchWiseClientListHavingOverdue(string transDate, string branchId)
        {
            if (string.Equals(branchId?.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                branchId = null;
            }
            //  date mandatory.
            if (string.IsNullOrWhiteSpace(transDate))
            {
                return BadRequest(new
                {
                    message = "Reporting date is required."
                });
            }

            //if (string.IsNullOrWhiteSpace(branchId))
            //{
            //    return BadRequest(new
            //    {
            //        message = "Branch is required."
            //    });
            //}



            try
            {
                var data = await _loanDashboardRepository.GetBranchWiseClientListHavingOverdue(
                                                  transDate, branchId);
                if (data == null || !data.Any())
                {
                    return NotFound(new
                    {
                        message = "No data found for the selected reporting date and branch."
                    });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                // Log the actual exception in production.
                return StatusCode(500, new
                {
                    message = "Failed to retrieve top overdue clients.",
                    detail = ex.Message
                });
            }
        }


        [HttpGet("getRescheduledClientListHavingOverdue")]
        public async Task<IActionResult> GetBranchWiseRescheduledClientListHavingOverdue(string transDate, string branchId, 
                                                                                        int overdueFlag,int unclassifiedFlag)
        {
            if (string.Equals(branchId?.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                branchId = null;
            }
            //  date mandatory.
            if (string.IsNullOrWhiteSpace(transDate))
            {
                return BadRequest(new
                {
                    message = "Reporting date is required."
                });
            }

            try
            {
                var data = await _loanDashboardRepository.GetBranchWiseRescheduledClientListHavingOverdue(
                                                  transDate, branchId,overdueFlag,unclassifiedFlag);
                if (data == null || !data.Any())
                {
                    return NotFound(new
                    {
                        message = "No data found for the selected reporting date and branch."
                    });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                // Log the actual exception in production.
                return StatusCode(500, new
                {
                    message = "Failed to retrieve top overdue clients.",
                    detail = ex.Message
                });
            }
        }


        [HttpGet("getBranchWiseRecoveryPosition")]
        public async Task<IActionResult> GetBranchWiseRecoveryPosition(string transDate, string branchId, int? optionFlag)
        {
            if (string.Equals(branchId?.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                branchId = null;
            }
            if (optionFlag == 2)
            {
                optionFlag = null;
            }
            //  date is mandatory.
            if (string.IsNullOrWhiteSpace(transDate))
            {
                return BadRequest(new
                {
                    message = "Reporting date is required."
                });
            }
            try
            {
                var data = await _loanDashboardRepository.GetBranchWiseRecoveryPosition(
                                                  transDate, branchId, optionFlag);
                if (data == null || !data.Any())
                {
                    return NotFound(new
                    {
                        message = "No data found for the selected reporting date and branch."
                    });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                // Log the actual exception in production.
                return StatusCode(500, new
                {
                    message = "Failed to retrieve top overdue clients.",
                    detail = ex.Message
                });
            }
        }


        
        [HttpGet("getBranchWiseSuspensePosition")]
        public async Task<IActionResult> GetBranchWiseSuspensePosition(string transDate,string branchId, int? optionFlag)
        {
            if (string.Equals(branchId?.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                branchId = null;
            }
            if (optionFlag == 2)
            {
                optionFlag = null;
            }
            //  date is mandatory.
            if (string.IsNullOrWhiteSpace(transDate))
            {
                return BadRequest(new
                {
                    message = "Reporting date is required."
                });
            }
            try
            {
                var result = await _loanDashboardRepository.GetBranchWiseSuspensePosition(transDate, branchId,optionFlag);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ErrorCode = 1,
                    ErrorMessage = ex.Message
                });
            }
        }

        //new
        [HttpGet("getBranchWiseLoanDisbursementPosition")]
        public async Task<IActionResult> GetLoanDisbursementPosition(string transDate, string branchId)
        {
            if (string.Equals(branchId?.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                branchId = null;
            }
            //  date is mandatory.
            if (string.IsNullOrWhiteSpace(transDate))
            {
                return BadRequest(new
                {
                    message = "Reporting date is required."
                });
            }
            try
            {
                var result = await _loanDashboardRepository.GetLoanDisbursementPosition(transDate, branchId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ErrorCode = 1,
                    ErrorMessage = ex.Message
                });
            }
        }
    }
}
