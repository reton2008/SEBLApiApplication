using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using RBSManagement.Models;
using RBSManagement.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository
{
    public class IcrrRatingRepository: IIcrrRatingRepository
    {
        private readonly DatabaseContextReadOnly2 _dbConnection;
        private readonly DatabaseContextReadOnly3 _dbConnectionCmis;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        QueryResult queryResults = new();

        public IcrrRatingRepository(IConfiguration configuration, DatabaseContextReadOnly2 dbConnection,
            DatabaseContextReadOnly3 dbConnectionCmis, IOptions<AppSettings> appSettings, IGetLogedInUserInfo getLogedInUserInfo)
        {
            _dbConnection = dbConnection;
            _dbConnectionCmis = dbConnectionCmis;
            _appSettings = appSettings.Value;
            _configuration = configuration;
            _getLogedInUserInfo = getLogedInUserInfo;
            queryResults = new QueryResult();
        }

        /********************************************************************************************************************/
        public List<icrr_npl_status_info> getNplStatusInfoList()
        {
            List<icrr_npl_status_info> StatusInfoList = new List<icrr_npl_status_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_loan.fsp_get_npl_status_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    icrr_npl_status_info statusInfo = new icrr_npl_status_info();

                    statusInfo.lon_status_id = result.LON_STATUS_ID.ToString();
                    statusInfo.lon_status_nm = result.LON_STATUS_NM.ToString();
                    StatusInfoList.Add(statusInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return StatusInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public QueryResult createIcrrRating(icrr_rating_info icrrRatingInfo)
        {
            var queryResults = new QueryResult();

            try
            {
                var sql = @"
             INSERT INTO CMIS_CUS_ICRR_RATING
             (
         
                 CUSTOMER_ID,
                 GROUP_ID,
                 IS_RATING_REQUIRED,
                 IS_RATING_CONDUCTED,
                 RATING_YEAR,
                 RATING_DATE,
                 RATING_ID,
                 RATING_SCORE,
                 REMARKS,
                 FINANCIAL_DATE,
                 FINANCIAL_TYPE_ID,
                 FINANCIAL_STATUS_ID,
                 REVENUE_AMOUNT,
                 EBITDA_AMOUNT,
                 NET_PROFIT,
                 TOTAL_ASSET,
                 TOTAL_LIABILITY,
                 TOTAL_BANKING_EXPOSURE,
                 DEBT_TO_EQUITY_RATIO,
                 LAST_CIB_REPORT_DATE,
                 CIB_STATUS_ID,
                 MAKE_BY,
                 MAKE_DATE,
                 USER_BRANCH_ID
             )
             VALUES
             (               
                 :p_customer_id,
                 :p_group_id,
                 :p_is_rating_required,
                 :p_is_rating_conducted,
                 :p_rating_year,
                 :p_rating_date,
                 :p_rating_id,
                 :p_rating_score,
                 :p_remarks,
                 :p_financial_date,
                 :p_financial_type_id,
                 :p_financial_status_id,
                 :p_revenue_amount,
                 :p_ebitda_amount,
                 :p_net_profit,
                 :p_total_asset,
                 :p_total_liability,
                 :p_total_banking_exposure,
                 :p_debt_to_equity_ratio,
                 :p_last_cib_report_date,
                 :p_cib_status_id,
                 :p_make_by,
                  SYSDATE,
                 :p_branch_id
             )";

                var param = new OracleDynamicParameters();

                param.Add("p_id", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.Id);
                param.Add("p_customer_id", OracleDbType.NVarchar2, ParameterDirection.Input, icrrRatingInfo.CustomerId);
                param.Add("p_group_id", OracleDbType.NVarchar2, ParameterDirection.Input, icrrRatingInfo.GroupId);
                param.Add("p_is_rating_required", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.IsRatingRequired);
                param.Add("p_is_rating_conducted", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.IsRatingConducted);
                param.Add("p_rating_year", OracleDbType.Varchar2, ParameterDirection.Input, icrrRatingInfo.RatingYear);
                param.Add("p_rating_date", OracleDbType.Date, ParameterDirection.Input,
                          string.IsNullOrEmpty(icrrRatingInfo.RatingDate) ? (DateTime?)null
                          : DateTime.ParseExact(icrrRatingInfo.RatingDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                param.Add("p_rating_id", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.RatingId);
                param.Add("p_rating_score", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.RatingScore);
                param.Add("p_remarks", OracleDbType.Varchar2, ParameterDirection.Input, icrrRatingInfo.Remarks);
                param.Add("p_financial_date", OracleDbType.Date, ParameterDirection.Input,
                           string.IsNullOrEmpty(icrrRatingInfo.FinancialDate) ? (DateTime?)null
                           : DateTime.ParseExact(icrrRatingInfo.FinancialDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                param.Add("p_financial_type_id", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.FinancialTypeId);
                param.Add("p_financial_status_id", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.FinancialStatusId);
                param.Add("p_revenue_amount", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.RevenueAmount);
                param.Add("p_ebitda_amount", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.EbitdaAmount);
                param.Add("p_net_profit", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.NetProfit);
                param.Add("p_total_asset", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.TotalAsset);
                param.Add("p_total_liability", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.TotalLiability);
                param.Add("p_total_banking_exposure", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.TotalBankingExposure);
                param.Add("p_debt_to_equity_ratio", OracleDbType.Decimal, ParameterDirection.Input, icrrRatingInfo.DebtToEquityRatio);
                param.Add("p_last_cib_report_date", OracleDbType.Date, ParameterDirection.Input,
                          string.IsNullOrEmpty(icrrRatingInfo.LastCibReportDate) ? (DateTime?)null
                          : DateTime.ParseExact(icrrRatingInfo.LastCibReportDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                param.Add("p_cib_status_id", OracleDbType.NVarchar2, ParameterDirection.Input, icrrRatingInfo.CibStatusId);

                param.Add("p_make_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._cbs_user_id);
                param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._branch_id);

                //param.Add("p_make_by", OracleDbType.NVarchar2, ParameterDirection.Input, "rakibul5675");
                //param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, "0001");

                _dbConnectionCmis.Db.Execute(sql, param);

                queryResults.status_code = "S";
            }
            catch (Exception ex)
            {
                queryResults.status_code = "E";
                queryResults.error_msg = ex.Message;
            }

            return queryResults;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<get_icrr_rating_info> getIcrrRatingInfo()
        {
            List<get_icrr_rating_info> ratingList = new();

            try
            {

                var param = new OracleDynamicParameters();
                // Get the logged-in user's branch
                string branchId = _getLogedInUserInfo.getLogedInUserInfo()?._branch_id ?? "0000";
                



                param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

                string spName = _appSettings.DbPrefixCmis + "pkg_customer.fsp_get_icrr_rating_info";

                var resultSet = _dbConnectionCmis.Db.Query(spName, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var row in resultSet)
                {
                    ratingList.Add(new get_icrr_rating_info
                    {
                        Id = row.ID == null ? 0 : Convert.ToInt64(row.ID),

                        CustomerId = row.CUSTOMER_ID?.ToString() ?? string.Empty,
                        CustomerName = row.CUSTOMER_FULL_NM?.ToString() ?? string.Empty,

                        GroupId = row.GROUP_ID?.ToString() ?? string.Empty,
                        GroupName = row.GROUP_NM?.ToString() ?? string.Empty,


                        IsRatingRequired = Convert.ToInt32(row.IS_RATING_REQUIRED) == 1 ? "Yes" : "No",
                        IsRatingConducted = Convert.ToInt32(row.IS_RATING_CONDUCTED) == 1 ? "Yes" : "No",


                        RatingYear = row.RATING_YEAR?.ToString() ?? string.Empty,
                        RatingDate = (row.RATING_DATE as DateTime?)?.ToString("dd-MM-yyyy") ?? string.Empty,
                        RatingId = row.RATING_ID == null ? 0 : Convert.ToInt32(row.RATING_ID),
                        RatingScore = row.RATING_SCORE == null ? 0 : Convert.ToDecimal(row.RATING_SCORE),

                        Remarks = row.REMARKS?.ToString() ?? string.Empty,


                        FinancialDate = (row.FINANCIAL_DATE as DateTime?)?.ToString("dd-MM-yyyy") ?? string.Empty,
                        FinancialTypeId = row.FINANCIAL_TYPE_ID == null ? 0 : Convert.ToInt32(row.FINANCIAL_TYPE_ID),
                        FinancialStatusId = row.FINANCIAL_STATUS_ID == null ? 0 : Convert.ToInt32(row.FINANCIAL_STATUS_ID),

                        RevenueAmount = row.REVENUE_AMOUNT == null ? 0 : Convert.ToDecimal(row.REVENUE_AMOUNT),
                        EbitdaAmount = row.EBITDA_AMOUNT == null ? 0 : Convert.ToDecimal(row.EBITDA_AMOUNT),
                        NetProfit = row.NET_PROFIT == null ? 0 : Convert.ToDecimal(row.NET_PROFIT),

                        TotalAsset = row.TOTAL_ASSET == null ? 0 : Convert.ToDecimal(row.TOTAL_ASSET),
                        TotalLiability = row.TOTAL_LIABILITY == null ? 0 : Convert.ToDecimal(row.TOTAL_LIABILITY),
                        TotalBankingExposure = row.TOTAL_BANKING_EXPOSURE == null ? 0 : Convert.ToDecimal(row.TOTAL_BANKING_EXPOSURE),

                        DebtToEquityRatio = row.DEBT_TO_EQUITY_RATIO == null ? 0 : Convert.ToDecimal(row.DEBT_TO_EQUITY_RATIO),

                        LastCibReportDate = (row.LAST_CIB_REPORT_DATE as DateTime?)?.ToString("dd-MM-yyyy") ?? string.Empty,

                        CibStatusId = row.CIB_STATUS_ID?.ToString() ?? string.Empty,
                        CibStatusName = row.CIB_STATUS_NAME?.ToString() ?? string.Empty,

                        MakeBy = row.MAKE_BY?.ToString() ?? string.Empty

                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching ICRR Rating data: " + ex.Message, ex);
            }

            return ratingList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public QueryResult UpdateIcrrRating(icrr_rating_info model)
        {
            var result = new QueryResult();

            try
            {
                var sql = @"
             UPDATE CMIS_CUS_ICRR_RATING
             SET
                 CUSTOMER_ID = :p_customer_id,
                 GROUP_ID = :p_group_id,
                 IS_RATING_REQUIRED = :p_is_rating_required,
                 IS_RATING_CONDUCTED = :p_is_rating_conducted,
                 RATING_YEAR = :p_rating_year,
                 RATING_DATE = :p_rating_date,
                 RATING_ID = :p_rating_id,
                 RATING_SCORE = :p_rating_score,
                 REMARKS = :p_remarks,
                 FINANCIAL_DATE = :p_financial_date,
                 FINANCIAL_TYPE_ID = :p_financial_type_id,
                 FINANCIAL_STATUS_ID = :p_financial_status_id,
                 REVENUE_AMOUNT = :p_revenue_amount,
                 EBITDA_AMOUNT = :p_ebitda_amount,
                 NET_PROFIT = :p_net_profit,
                 TOTAL_ASSET = :p_total_asset,
                 TOTAL_LIABILITY = :p_total_liability,
                 TOTAL_BANKING_EXPOSURE = :p_total_banking_exposure,
                 DEBT_TO_EQUITY_RATIO = :p_debt_to_equity_ratio,
                 LAST_CIB_REPORT_DATE = :p_last_cib_report_date,
                 CIB_STATUS_ID = :p_cib_status_id,
                 MAKE_BY = :p_make_by,
                 MAKE_DATE = SYSDATE,
                 USER_BRANCH_ID = :p_branch_id
             WHERE ID = :p_id";

                var param = new OracleDynamicParameters();

                param.Add("p_id", OracleDbType.Decimal, ParameterDirection.Input, model.Id);
                param.Add("p_customer_id", OracleDbType.NVarchar2, ParameterDirection.Input, model.CustomerId);
                param.Add("p_group_id", OracleDbType.NVarchar2, ParameterDirection.Input, model.GroupId);
                param.Add("p_is_rating_required", OracleDbType.Decimal, ParameterDirection.Input, model.IsRatingRequired);
                param.Add("p_is_rating_conducted", OracleDbType.Decimal, ParameterDirection.Input, model.IsRatingConducted);
                param.Add("p_rating_year", OracleDbType.Varchar2, ParameterDirection.Input, model.RatingYear);
                param.Add("p_rating_date", OracleDbType.Date, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(model.RatingDate)
                        ? (DateTime?)null
                        : DateTime.ParseExact(model.RatingDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                param.Add("p_rating_id", OracleDbType.Decimal, ParameterDirection.Input, model.RatingId);
                param.Add("p_rating_score", OracleDbType.Decimal, ParameterDirection.Input, model.RatingScore);
                param.Add("p_remarks", OracleDbType.Varchar2, ParameterDirection.Input, model.Remarks);
                param.Add("p_financial_date", OracleDbType.Date, ParameterDirection.Input,
                    string.IsNullOrEmpty(model.FinancialDate)
                        ? (DateTime?)null
                        : DateTime.ParseExact(model.FinancialDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                param.Add("p_financial_type_id", OracleDbType.Decimal, ParameterDirection.Input, model.FinancialTypeId);
                param.Add("p_financial_status_id", OracleDbType.Decimal, ParameterDirection.Input, model.FinancialStatusId);
                param.Add("p_revenue_amount", OracleDbType.Decimal, ParameterDirection.Input, model.RevenueAmount);
                param.Add("p_ebitda_amount", OracleDbType.Decimal, ParameterDirection.Input, model.EbitdaAmount);
                param.Add("p_net_profit", OracleDbType.Decimal, ParameterDirection.Input, model.NetProfit);
                param.Add("p_total_asset", OracleDbType.Decimal, ParameterDirection.Input, model.TotalAsset);
                param.Add("p_total_liability", OracleDbType.Decimal, ParameterDirection.Input, model.TotalLiability);
                param.Add("p_total_banking_exposure", OracleDbType.Decimal, ParameterDirection.Input, model.TotalBankingExposure);
                param.Add("p_debt_to_equity_ratio", OracleDbType.Decimal, ParameterDirection.Input, model.DebtToEquityRatio);
                param.Add("p_last_cib_report_date", OracleDbType.Date, ParameterDirection.Input,
                    string.IsNullOrEmpty(model.LastCibReportDate)
                        ? (DateTime?)null
                        : DateTime.ParseExact(model.LastCibReportDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                param.Add("p_cib_status_id", OracleDbType.NVarchar2, ParameterDirection.Input, model.CibStatusId);
                param.Add("p_make_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._cbs_user_id);
                param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._branch_id);

                //param.Add("p_make_by", OracleDbType.NVarchar2, ParameterDirection.Input, "rakibul5675");
                //param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, "0001");

                var affectedRows = _dbConnectionCmis.Db.Execute(sql, param);

                if (affectedRows == 0)
                {
                    result.status_code = "E";
                    result.error_msg = "Record not found";
                }
                else
                {
                    result.status_code = "S";
                }
            }
            catch (Exception ex)
            {
                result.status_code = "E";
                result.error_msg = ex.Message;
            }

            return result;
        }

        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public QueryResult DeleteIcrrRating(decimal id)
        {
            var result = new QueryResult();

            try
            {
                var sql = @"
             UPDATE CMIS_CUS_ICRR_RATING
             SET
                 ACTIVE_FLAG = 0,
                 MAKE_BY = :p_make_by,
                 MAKE_DATE = SYSDATE
             WHERE ID = :p_id";

                var param = new OracleDynamicParameters();
                param.Add("p_id", OracleDbType.Decimal, ParameterDirection.Input, id);
                param.Add("p_make_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._cbs_user_id);

                //param.Add("p_make_by", OracleDbType.NVarchar2, ParameterDirection.Input, "rakibul5675");

                var affectedRows = _dbConnectionCmis.Db.Execute(sql, param);

                if (affectedRows == 0)
                {
                    result.status_code = "E";
                    result.error_msg = "Record not found";
                }
                else
                {
                    result.status_code = "S";
                }
            }
            catch (Exception ex)
            {
                result.status_code = "E";
                result.error_msg = ex.Message;
            }

            return result;
        }

        /********************************************************************************************************************/
    }
}
