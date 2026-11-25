using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class NewLoanDisbursementPositionDto
    {
        public string Period { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
