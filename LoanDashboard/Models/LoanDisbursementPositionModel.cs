using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class LoanDisbursementPositionModel
    {
        public int Serial { get; set; }
        public string? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? AccountNo { get; set; }
        public string? AccountTitle { get; set; }
        public string? LoanType { get; set; }
        public DateTime? DisbursementDate { get; set; }
        public decimal? DisbursementAmount { get; set; }
        public string? LoanTenure { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? RepaymentFrequency { get; set; } 
        public decimal? EmiAmount { get; set; }
        public int? MoratoriumMonth { get; set; }
        public string? ConvertedFromAnotherLoan { get; set; } 
    }
}
