using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class LoanDashBoardDto
    {
        public string Period { get; set; } = string.Empty;

        public decimal TotalOutstandingAmt { get; set; }
        public decimal TotalOverdueAmount { get; set; }
        public decimal TotalIntSuspenseAmt { get; set; }
    }
}
