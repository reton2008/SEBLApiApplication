using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class LoanDashboardResponseDto
    {
        public List<LoanDashBoardDto> LoanSummary { get; set; } = new();

        public List<LoanRecoveryItemDto> Recovery { get; set; } = new();

        public List<NewLoanDisbursementPositionDto> NewLoanDisbursement { get; set; } = new();
    }
}
