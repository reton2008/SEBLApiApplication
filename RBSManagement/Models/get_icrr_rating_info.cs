using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class get_icrr_rating_info : BaseModel
    {
        #region Fields
        public long Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string GroupId { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string IsRatingRequired { get; set; } = string.Empty;
        public string IsRatingConducted { get; set; } = string.Empty;
        public string RatingYear { get; set; } = string.Empty;
        public string RatingDate { get; set; }
        public int RatingId { get; set; }
        public decimal RatingScore { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string FinancialDate { get; set; } = string.Empty;
        public int FinancialTypeId { get; set; }
        public int FinancialStatusId { get; set; }
        public decimal RevenueAmount { get; set; }
        public decimal EbitdaAmount { get; set; }
        public decimal NetProfit { get; set; }
        public decimal TotalAsset { get; set; }
        public decimal TotalLiability { get; set; }
        public decimal TotalBankingExposure { get; set; }
        public decimal DebtToEquityRatio { get; set; }
        public string LastCibReportDate { get; set; } = string.Empty;
        public string CibStatusId { get; set; } = string.Empty;
        public string CibStatusName { get; set; } = string.Empty;
        public string MakeBy { get; set; } = string.Empty;

        #endregion
    }


}
