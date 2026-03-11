using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class icrr_rating_info:BaseModel
    {
        #region Fields
        public long Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public string GroupId { get; set; } = string.Empty;
        public int IsRatingRequired { get; set; }
        public int IsRatingConducted { get; set; }
        public string RatingYear { get; set; } = string.Empty;
        public string RatingDate { get; set; } = string.Empty;
        public int RatingId { get; set; }
        public decimal RatingScore { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string FinancialDate { get; set; }
        public int FinancialTypeId { get; set; }
        public int FinancialStatusId { get; set; }
        public decimal RevenueAmount { get; set; }
        public decimal EbitdaAmount { get; set; }
        public decimal NetProfit { get; set; }
        public decimal TotalAsset { get; set; }
        public decimal TotalLiability { get; set; }
        public decimal TotalBankingExposure { get; set; }
        public decimal DebtToEquityRatio { get; set; }
        public string LastCibReportDate { get; set; }
        public string CibStatusId { get; set; } = string.Empty;
        public string MakeBy { get; set; } = string.Empty;

        #endregion

        public icrr_rating_info()
        {
                Id = 0;
                CustomerId=string.Empty;
                GroupId=string.Empty;
                IsRatingRequired=0;
                IsRatingConducted=0;
                RatingYear=string.Empty;
                RatingDate=string.Empty;
                RatingId=0;
                RatingScore=0;
                Remarks=string.Empty;
                FinancialDate= string.Empty;
                FinancialTypeId=0;
                FinancialStatusId=0;
                RevenueAmount=0;
                EbitdaAmount=0;
                NetProfit=0;
                TotalAsset=0;
                TotalLiability=0;
                TotalBankingExposure=0;
                DebtToEquityRatio=0;
                LastCibReportDate= string.Empty;
                CibStatusId=string.Empty;
                MakeBy=string.Empty;
                table_name = "CMIS_CUS_ICRR_RATING";
                primary_table_column = "Id";

        }
    }
}
