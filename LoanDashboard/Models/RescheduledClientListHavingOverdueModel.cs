using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class RescheduledClientListHavingOverdueModel
    {
        public DateTime? TransDate { get; set; }
        public int? Serial { get; set; }
        public string? BranchId { get; set; }
        public string? BranchName { get; set; }

        public string? AccountNo { get; set; }
        public string? CustomerId { get; set; }
        public string? GroupId { get; set; }
        public string? ClientName { get; set; }

        public string? ProductName { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? EffectiveDate { get; set; }

        public int? NoOfTimeRescheduled { get; set; }
        public decimal? InstallmentOverdueNo { get; set; }
        public decimal? InstallmentOverdueAmount { get; set; }

        public decimal? OsAmount { get; set; }
        public decimal? OverdueAmount { get; set; }

        public decimal? InstallOverdueNo { get; set; }
        public string? ResheduleFlag { get; set; }

        public decimal? UpToCurrentMonth { get; set; }
        public decimal? UpToCurrentYear { get; set; }
        public decimal? LastMonth { get; set; }
        public decimal? SecondLastMonth { get; set; }

        public decimal? InstallmentAmount { get; set; }
        public string? InstallFrequency { get; set; }
    }
}
