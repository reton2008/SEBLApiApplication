using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Models
{
    public class RecoveryPositionModel
    {
        
        public int? Serial { get; set; }
        public string? BranchId { get; set; }
        public string? BranchNm { get; set; }
        public string? AccountNo { get; set; }
        public string? AccountTitle { get; set; }
        public string? ProductName { get; set; }
        public string? ResheduleFlag { get; set; }
        public decimal? ClosingOsAmount { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? InstallOverdueNo { get; set; }
        public decimal? UpToCurrentMonth { get; set; }
        public decimal? UpToCurrentYear { get; set; }
        public decimal? LastMonth { get; set; }
        public decimal? SecondLastMonth { get; set; }




        //public DateTime? TransDate { get; set; }
        //public string? BranchName { get; set; }
        //public string? CustomerId { get; set; }
        //public string? GroupId { get; set; }
        //public string? ClientName { get; set; }
        //public decimal? OverdueAmount { get; set; }
        //public int? PastDueDays { get; set; }



    }
}
