using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class TopBranchWithHighestOverdueModel
    {
        public DateTime? TransDate { get; set; }
        public int? Serial { get; set; }

        public string? BranchName { get; set; }

        public decimal? OsAmount { get; set; }
        public decimal? OverdueAmount { get; set; }
        public decimal? OverduePercentage { get; set; }

        public decimal? UpToCurrentMonth { get; set; }
        public decimal? UpToCurrentYear { get; set; }
        public decimal? LastMonth { get; set; }
        public decimal? SecondLastMonth { get; set; }
    }
}
