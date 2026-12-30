using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class BranchWiseSuspensePositionModel
    {
        public int Serial { get; set; }
        public string BranchId { get; set; }
        public string BranchNm { get; set; }
        public string AccountNo { get; set; }
        public string AccountTitle { get; set; }
        public decimal? ClosingOsBalCcy { get; set; }
        public DateTime? ExpiryDt { get; set; }
        public decimal? ClosingIntSusBalCcy { get; set; }
    }
}
