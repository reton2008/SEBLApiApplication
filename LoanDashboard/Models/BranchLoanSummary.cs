using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class BranchLoanSummary
    {
        public DateTime? TransDate { get; set; }
        public string BranchId { get; set; }
        public decimal TotalOutstandingAmt { get; set; }
        public decimal TotalOverdueAmount { get; set; }
        public decimal TotalIntSuspenseAmt { get; set; }

        public decimal RecoveryCurrentMonth { get; set; }
        public decimal RecoveryLastMonth { get; set; }
        public decimal RecoverySecondLastMonth { get; set; }
        public decimal RecoveryCurrentYear { get; set; }

        public decimal DisbursementCurrentMonth { get; set; }
        public decimal DisbursementLastMonth { get; set; }
        public decimal DisbursementSecondLastMonth { get; set; }
        public decimal DisbursementCurrentYear { get; set; }
    }
}
