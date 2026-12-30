using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using LoanDashboard.Models;
using LoanDashboard.Repository.IRepository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Repository
{
    public class LoanDashboardRepository : ILoanDashBoard
    {
        private readonly DatabaseContextReadOnly2 _dbConnectionSeblmis;
        private readonly DatabaseContextReadOnly3 _dbConnectionCmis;
        private readonly DatabaseContextReadOnly4 _dbConnectionCmisReporting;
        QueryResult queryResults = new();
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;

        public LoanDashboardRepository(IConfiguration configuration,
                                       DatabaseContextReadOnly2 dbConnectionSeblmis,
                                       DatabaseContextReadOnly3 dbConnectionCmis,
                                       DatabaseContextReadOnly4 dbConnectionCmisReporting,
                                       IOptions<AppSettings> appSettings,
                                       IGetLogedInUserInfo getLogedInUserInfo)
        {
            _dbConnectionSeblmis = dbConnectionSeblmis;
            _dbConnectionCmis = dbConnectionCmis;
            _dbConnectionCmisReporting = dbConnectionCmisReporting;
            _appSettings = appSettings.Value;
            _configuration = configuration;
            _getLogedInUserInfo = getLogedInUserInfo;
            queryResults = new QueryResult();
        }

        // 1 Lakh = 1,00,000 BDT
        const decimal Lakh = 100000;

        private List<BranchLoanSummary> GetBranchLoanSummary(string branchId, string transDate)
        {
            var param = new OracleDynamicParameters();
            param.Add("PTRANS_DATE", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
            param.Add("PBRANCH_ID", OracleDbType.Varchar2, ParameterDirection.Input,
                string.IsNullOrWhiteSpace(branchId) ? null : branchId);
            param.Add("PRESULT", OracleDbType.RefCursor, ParameterDirection.ReturnValue);

            string query = @"
                BEGIN
                    :PRESULT := " + _appSettings.DbPrefixCmisReporting + @"get_branch_loan_summary(
                        :PTRANS_DATE,
                        :PBRANCH_ID
                    );
                END;";

            var resultSet = _dbConnectionCmisReporting.Db.Query<BranchLoanSummary>(query, param, commandType: CommandType.Text);
            return resultSet.ToList();
        }

        //private LoanDashBoardDto CreateLoanDashboardData(string period, List<BranchLoanSummary> data)
        //{
        //    if (data == null || data.Count == 0)
        //    {
        //        return new LoanDashBoardDto
        //        {
        //            Period = period,
        //            TotalOutstandingAmt = 0,
        //            TotalOverdueAmount = 0,
        //            TotalIntSuspenseAmt = 0
        //        };
        //    }



        //    return new LoanDashBoardDto
        //    {
        //        Period = period,

        //        TotalOutstandingAmt = data.Sum(x =>x.TotalOutstandingAmt) / Lakh,
        //        TotalOverdueAmount  = data.Sum(x =>x.TotalOverdueAmount) / Lakh,
        //        TotalIntSuspenseAmt = data.Sum(x =>x.TotalIntSuspenseAmt) / Lakh,

        //        RecoveryCurrentMonth = data.Sum(x => x.RecoveryCurrentMonth) / Lakh,
        //        RecoveryLastMonth = data.Sum(x => x.RecoveryLastMonth) / Lakh,
        //        RecoverySecondLastMonth = data.Sum(x => x.RecoverySecondLastMonth) / Lakh,
        //        RecoveryCurrentYear = data.Sum(x => x.RecoveryCurrentYear) / Lakh

        //    };
        //}

        //public async Task<List<LoanDashBoardDto>> GetLoanDashboardChartData(string branchId, string transDate)
        //{
        //    var result = new List<LoanDashBoardDto>();
        //    try
        //    {
        //        // Mandatory validation
        //        if (string.IsNullOrWhiteSpace(transDate))
        //        {
        //            throw new ArgumentException("transDate is mandatory.");
        //        }

        //        // Validate input date
        //        if (!DateTime.TryParseExact(
        //                transDate,"dd/MM/yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out DateTime inputDate))
        //        {
        //            throw new ArgumentException("Invalid transDate. Expected format: dd/MM/yyyy");
        //        }

        //        // ---------------------------------------------------------
        //        // Calculate required dates
        //        // ---------------------------------------------------------           
        //        DateTime asOnDate = inputDate;
        //        // Last month's month-end date
        //        DateTime lastMonthDate = new DateTime(inputDate.Year,inputDate.Month,1).AddDays(-1);
        //        // Second-last month's month-end date
        //        DateTime secondLastMonthDate = new DateTime(lastMonthDate.Year,lastMonthDate.Month,1).AddDays(-1);
        //        // First day of current year
        //        DateTime firstDayOfYear = new DateTime(inputDate.Year,1,1);


        //        string asOnDateString = asOnDate.ToString("dd/MM/yyyy");
        //        string lastMonthDateString = lastMonthDate.ToString("dd/MM/yyyy");
        //        string secondLastMonthDateString =secondLastMonthDate.ToString("dd/MM/yyyy");
        //        string firstDayOfYearString =firstDayOfYear.ToString("dd/MM/yyyy");

        //        // ---------------------------------------------------------
        //        // Get data from existing Oracle function
        //        // ---------------------------------------------------------
        //        var asOnData = GetBranchLoanSummary(branchId, asOnDateString);
        //        var lastMonthData = GetBranchLoanSummary(branchId, lastMonthDateString);
        //        var secondLastMonthData = GetBranchLoanSummary(branchId, secondLastMonthDateString);
        //        var firstDayOfYearData = GetBranchLoanSummary(branchId, firstDayOfYearString);

        //        // ---------------------------------------------------------
        //        // Create response
        //        // ---------------------------------------------------------
        //        result.Add(CreateLoanDashboardData(/*"As On 1st Day Of Year"*/firstDayOfYearString,firstDayOfYearData));
        //        result.Add(CreateLoanDashboardData(/*"As On 2nd Last Month"*/secondLastMonthDateString,secondLastMonthData));
        //        result.Add(CreateLoanDashboardData(/*"As On Last Month"*/lastMonthDateString,lastMonthData));
        //        result.Add(CreateLoanDashboardData(/*"As On Date"*/asOnDateString,asOnData));

        //        return await Task.FromResult(result);
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        private LoanDashBoardDto CreateLoanDashboardData(string period, List<BranchLoanSummary> data)
        {
            return new LoanDashBoardDto
            {
                Period = period,

                TotalOutstandingAmt =data.Sum(x => x.TotalOutstandingAmt) / Lakh,
                TotalOverdueAmount =data.Sum(x => x.TotalOverdueAmount) / Lakh,
                TotalIntSuspenseAmt =data.Sum(x => x.TotalIntSuspenseAmt) / Lakh
            };
        }

        private List<LoanRecoveryItemDto> CreateLoanRecoveryData(List<BranchLoanSummary> data,DateTime inputDate)
        {
            Console.WriteLine("Recov:" + data);
            DateTime lastMonthDate =new DateTime(inputDate.Year, inputDate.Month, 1).AddDays(-1);
            DateTime secondLastMonthDate =new DateTime(lastMonthDate.Year, lastMonthDate.Month, 1).AddDays(-1);
            DateTime firstDayOfYear =new DateTime(inputDate.Year, 1, 1);

            return new List<LoanRecoveryItemDto>
            {     
                    new LoanRecoveryItemDto
                    {
                        //Period = firstDayOfYear.ToString("dd/MM/yyyy"),//date format
                        Period = "Upto Current Year",                    //date spelling
                        Amount = data.Sum(x => x.RecoveryCurrentYear) / Lakh
                    },
                    new LoanRecoveryItemDto
                    {
                        //Period = secondLastMonthDate.ToString("dd/MM/yyyy"),//date format
                        //Period = secondLastMonthDate.ToString("MMMM, yy"),     //date spelling
                        Period = $"During {secondLastMonthDate:MMMM, yy}",
                        Amount = data.Sum(x => x.RecoverySecondLastMonth) / Lakh
                    },
                    new LoanRecoveryItemDto
                    {
                        //Period = lastMonthDate.ToString("dd/MM/yyyy"),//date format
                        //Period = lastMonthDate.ToString("MMMM, yy"),     //date spelling
                        Period = $"During {lastMonthDate:MMMM, yy}",
                        Amount = data.Sum(x => x.RecoveryLastMonth) / Lakh
                    },
                    new LoanRecoveryItemDto
                    {
                        //Period = inputDate.ToString("dd/MM/yyyy"),//date format
                        Period = $"During {inputDate:MMMM, yy}",        //date spelling
                        Amount = data.Sum(x => x.RecoveryCurrentMonth) / Lakh
                    }
        
            };
        }

        private List<NewLoanDisbursementPositionDto> CreateLoanDisbursementPosition(List<BranchLoanSummary> data, DateTime inputDate)
        {
            Console.WriteLine("Dis:"+data);
            DateTime lastMonthDate = new DateTime(inputDate.Year, inputDate.Month, 1).AddDays(-1);
            DateTime secondLastMonthDate = new DateTime(lastMonthDate.Year, lastMonthDate.Month, 1).AddDays(-1);
            DateTime firstDayOfYear = new DateTime(inputDate.Year, 1, 1);

            return new List<NewLoanDisbursementPositionDto>
            {
                    new NewLoanDisbursementPositionDto
                    {                       
                        Period = "Upto Current Year",                    
                        Amount = data.Sum(x => x.DisbursementCurrentYear) / Lakh
                    },
                    new NewLoanDisbursementPositionDto
                    {                       
                        Period = $"During {secondLastMonthDate:MMMM, yy}",
                        Amount = data.Sum(x => x.DisbursementSecondLastMonth) / Lakh
                    },
                    new NewLoanDisbursementPositionDto
                    {
                        Period = $"During {lastMonthDate:MMMM, yy}",
                        Amount = data.Sum(x => x.DisbursementLastMonth) / Lakh
                    },
                    new NewLoanDisbursementPositionDto
                    {
                        Period = $"During {inputDate:MMMM, yy}",
                        Amount = data.Sum(x => x.DisbursementCurrentMonth) / Lakh
                    }

            };
        }
        public async Task<LoanDashboardResponseDto> GetLoanDashboardChartData(string branchId, string transDate)
        {
            // Mandatory validation
            if (string.IsNullOrWhiteSpace(transDate))
            {
                throw new ArgumentException("transDate is mandatory.");
            }

            // Validate input date
            if (!DateTime.TryParseExact(
                    transDate,"dd/MM/yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out DateTime inputDate))
            {
                throw new ArgumentException(
                    "Invalid transDate. Expected format: dd/MM/yyyy");
            }

            // Calculate reporting dates for loan summary.
            DateTime asOnDate = inputDate;
            DateTime lastMonthDate =new DateTime(inputDate.Year, inputDate.Month, 1).AddDays(-1);
            DateTime secondLastMonthDate =new DateTime(lastMonthDate.Year, lastMonthDate.Month, 1).AddDays(-1);
            DateTime firstDayOfYear =new DateTime(inputDate.Year, 1, 1);

            string asOnDateString =asOnDate.ToString("dd/MM/yyyy");
            string lastMonthDateString =lastMonthDate.ToString("dd/MM/yyyy");
            string secondLastMonthDateString =secondLastMonthDate.ToString("dd/MM/yyyy");
            string firstDayOfYearString =firstDayOfYear.ToString("dd/MM/yyyy");


            // Loan summary: four reporting-date queries.
            var firstDayOfYearData =GetBranchLoanSummary(branchId, firstDayOfYearString);
            var secondLastMonthData =GetBranchLoanSummary(branchId, secondLastMonthDateString);
            var lastMonthData =GetBranchLoanSummary(branchId, lastMonthDateString);
            var asOnData =GetBranchLoanSummary(branchId, asOnDateString);


            // Recovery: reuse the selected reporting date's data.
            // No separate recovery queries are required.
            var recoveryData =CreateLoanRecoveryData(asOnData, inputDate);
            var disbursementData = CreateLoanDisbursementPosition(asOnData, inputDate);


            // Build response.
            var response = new LoanDashboardResponseDto
            {
                LoanSummary = new List<LoanDashBoardDto>
                    {
                        CreateLoanDashboardData(firstDayOfYearString,firstDayOfYearData),
                        CreateLoanDashboardData(secondLastMonthDateString,secondLastMonthData),
                        CreateLoanDashboardData(lastMonthDateString,lastMonthData),
                        CreateLoanDashboardData(asOnDateString,asOnData)
                    },

                Recovery = recoveryData,
                NewLoanDisbursement = disbursementData
            };

            return await Task.FromResult(response);
        }


        #region Details Part
        public async Task<IEnumerable<TopOverdueClientModel>>
            GetTopOverdueClientsAsync(string? branchId, string transDate, string topNo)
        {
            var param = new OracleDynamicParameters();

            param.Add("ptrans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
            param.Add("ptop_no", OracleDbType.Varchar2, ParameterDirection.Input, topNo);
            param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
            param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);

            // Stored procedure name with CMIS Reporting schema prefix.
            string spName = _appSettings.DbPrefixCmisReporting + "rsp_get_top_overdue_client";


            var resultSet = _dbConnectionCmisReporting.Db
                .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();

            var result = resultSet.Select(row =>
            {
                var data = (IDictionary<string, object>)row;

                object? GetValue(string column)
                {
                    return data.TryGetValue(column, out var value)
                        && value != null
                        && value != DBNull.Value
                            ? value
                            : null;
                }

                return new TopOverdueClientModel
                {
                    TransDate = GetValue("TRANS_DATE") == null
                        ? null
                        : Convert.ToDateTime(GetValue("TRANS_DATE")),

                    Serial = GetValue("SERIAL") == null
                        ? null
                        : Convert.ToInt32(GetValue("SERIAL")),

                    BranchName = GetValue("BRANCH_NM")?.ToString(),
                    CustomerId = GetValue("CUSTOMER_ID")?.ToString(),
                    GroupId = GetValue("GROUP_ID")?.ToString(),
                    ClientName = GetValue("CUSTOMER_NM")?.ToString(),

                    OsAmount = GetValue("OUTSTANDING_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OUTSTANDING_AMT")) / Lakh,

                    OverdueAmount = GetValue("OVERDUE_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OVERDUE_AMT")) / Lakh,

                    UpToCurrentMonth = GetValue("RECOVERY_CURRENT_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_MONTH")) / Lakh,

                    UpToCurrentYear = GetValue("RECOVERY_CURRENT_YEAR") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_YEAR")) / Lakh,

                    LastMonth = GetValue("RECOVERY_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_LAST_MONTH")) / Lakh,

                    SecondLastMonth = GetValue("RECOVERY_SECOND_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_SECOND_LAST_MONTH")) / Lakh

                };
            }).ToList();

            return result;

        }


        public async Task<IEnumerable<TopBranchWithHighestOverdueModel>>
            GetTopBranchWithHighestOverdueAsync(string transDate, string topNo)
        {
            var param = new OracleDynamicParameters();

            param.Add("ptrans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
            param.Add("ptop_no", OracleDbType.Varchar2, ParameterDirection.Input, topNo);
            param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);

            // Stored procedure name with CMIS Reporting schema prefix.
            string spName = _appSettings.DbPrefixCmisReporting + "rsp_get_top_overdue_branch";


            var resultSet = _dbConnectionCmisReporting.Db
                .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();

            var result = resultSet.Select(row =>
            {
                var data = (IDictionary<string, object>)row;

                object? GetValue(string column)
                {
                    return data.TryGetValue(column, out var value)
                        && value != null
                        && value != DBNull.Value
                            ? value
                            : null;
                }

                return new TopBranchWithHighestOverdueModel
                {
                    TransDate = GetValue("TRANS_DATE") == null
                        ? null
                        : Convert.ToDateTime(GetValue("TRANS_DATE")),

                    Serial = GetValue("SERIAL") == null
                        ? null
                        : Convert.ToInt32(GetValue("SERIAL")),

                    BranchName = GetValue("BRANCH_NM")?.ToString(),


                    OsAmount = GetValue("OUTSTANDING_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OUTSTANDING_AMT")) / Lakh,

                    OverdueAmount = GetValue("OVERDUE_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OVERDUE_AMT")) / Lakh,

                    OverduePercentage = (Convert.ToDecimal(GetValue("OVERDUE_AMT")) / Convert.ToDecimal(GetValue("OUTSTANDING_AMT"))) * 100,

                    UpToCurrentMonth = GetValue("RECOVERY_CURRENT_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_MONTH")) / Lakh,

                    UpToCurrentYear = GetValue("RECOVERY_CURRENT_YEAR") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_YEAR")) / Lakh,

                    LastMonth = GetValue("RECOVERY_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_LAST_MONTH")) / Lakh,

                    SecondLastMonth = GetValue("RECOVERY_SECOND_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_SECOND_LAST_MONTH")) / Lakh

                };
            }).ToList();

            return result;

        }


        public async Task<IEnumerable<ClientListHavingOverdueModel>>
            GetBranchWiseClientListHavingOverdue(string transDate, string branchId)
        {
            var param = new OracleDynamicParameters();

            param.Add("ptrans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
            param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
            param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);

            // Stored procedure name with CMIS Reporting schema prefix.
            string spName = _appSettings.DbPrefixCmisReporting + "rsp_get_overdue_client_list";


            var resultSet = _dbConnectionCmisReporting.Db
                .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();

            var result = resultSet.Select(row =>
            {
                var data = (IDictionary<string, object>)row;

                object? GetValue(string column)
                {
                    return data.TryGetValue(column, out var value)
                        && value != null
                        && value != DBNull.Value
                            ? value
                            : null;
                }

                return new ClientListHavingOverdueModel
                {
                    TransDate = GetValue("TRANS_DATE") == null
                        ? null
                        : Convert.ToDateTime(GetValue("TRANS_DATE")),

                    Serial = GetValue("SERIAL") == null
                        ? null
                        : Convert.ToInt32(GetValue("SERIAL")),
                    BranchId = GetValue("BRANCH_ID")?.ToString(),//
                    BranchName = GetValue("BRANCH_NM")?.ToString(),
                    AccountNo = GetValue("ACCOUNT_NO")?.ToString(),//
                    CustomerId = GetValue("CUSTOMER_ID")?.ToString(),
                    GroupId = GetValue("GROUP_ID")?.ToString(),
                    ClientName = GetValue("CUSTOMER_NM")?.ToString(),
                    ProductName = GetValue("PRODUCT_NM")?.ToString(),
                    ExpiryDate = GetValue("EXPIRY_DT") == null
                        ? null
                        : Convert.ToDateTime(GetValue("EXPIRY_DT")),

                    OsAmount = GetValue("OUTSTANDING_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OUTSTANDING_AMT")) / Lakh,

                    OverdueAmount = GetValue("OVERDUE_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OVERDUE_AMT")) / Lakh,
                    InstallOverdueNo = GetValue("INSTALL_OVERDUE_NO") == null
                        ? null
                        : Convert.ToInt32(GetValue("INSTALL_OVERDUE_NO")),
                    PastDueDays = Convert.ToInt32(GetValue("PAST_DUE_DAYS")),
                    ResheduleFlag = GetValue("RESHEDULE_FLAG")?.ToString(),

                    UpToCurrentMonth = GetValue("RECOVERY_CURRENT_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_MONTH")) / Lakh,

                    UpToCurrentYear = GetValue("RECOVERY_CURRENT_YEAR") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_YEAR")) / Lakh,

                    LastMonth = GetValue("RECOVERY_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_LAST_MONTH")) / Lakh,

                    SecondLastMonth = GetValue("RECOVERY_SECOND_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_SECOND_LAST_MONTH")) / Lakh

                };
            }).ToList();

            return result;

        }



        public async Task<IEnumerable<RescheduledClientListHavingOverdueModel>>
            GetBranchWiseRescheduledClientListHavingOverdue(string transDate, string branchId, int overdueFlag, int unclassifiedFlag)
        {
            var param = new OracleDynamicParameters();

            //param.Add("poverdue_flag", OracleDbType.Int32, ParameterDirection.Input, overdueFlag);
            //param.Add("punclassified_flag", OracleDbType.Int32, ParameterDirection.Input, unclassifiedFlag);

            param.Add("ptrans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
            param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
            param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);

            // Stored procedure name with CMIS Reporting schema prefix.
            string spName = _appSettings.DbPrefixCmisReporting + "rsp_get_reshedule_overdue_client_list";


            var resultSet = _dbConnectionCmisReporting.Db
                .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();

            var result = resultSet.Select(row =>
            {
                var data = (IDictionary<string, object>)row;

                object? GetValue(string column)
                {
                    return data.TryGetValue(column, out var value)
                        && value != null
                        && value != DBNull.Value
                            ? value
                            : null;
                }

                return new RescheduledClientListHavingOverdueModel
                {
                    TransDate = GetValue("TRANS_DATE") == null
                        ? null
                        : Convert.ToDateTime(GetValue("TRANS_DATE")),

                    Serial = GetValue("SERIAL") == null
                        ? null
                        : Convert.ToInt32(GetValue("SERIAL")),
                    BranchId = GetValue("BRANCH_ID")?.ToString(),
                    BranchName = GetValue("BRANCH_NM")?.ToString(),
                    AccountNo = GetValue("ACCOUNT_NO")?.ToString(),
                    CustomerId = GetValue("CUSTOMER_ID")?.ToString(),
                    GroupId = GetValue("GROUP_ID")?.ToString(),
                    ClientName = GetValue("CUSTOMER_NM")?.ToString(),
                    ProductName = GetValue("PRODUCT_NM")?.ToString(),
                    ExpiryDate = GetValue("EXPIRY_DT") == null
                        ? null
                        : Convert.ToDateTime(GetValue("EXPIRY_DT")),

                    OsAmount = GetValue("OUTSTANDING_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OUTSTANDING_AMT")) / Lakh,

                    OverdueAmount = GetValue("OVERDUE_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("OVERDUE_AMT")) / Lakh,
                    InstallOverdueNo = GetValue("INSTALL_OVERDUE_NO") == null
                        ? null
                        : Convert.ToDecimal(GetValue("INSTALL_OVERDUE_NO")),
                    ResheduleFlag = GetValue("RESHEDULE_FLAG")?.ToString(),

                    UpToCurrentMonth = GetValue("RECOVERY_CURRENT_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_MONTH")) / Lakh,

                    UpToCurrentYear = GetValue("RECOVERY_CURRENT_YEAR") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_YEAR")) / Lakh,

                    LastMonth = GetValue("RECOVERY_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_LAST_MONTH")) / Lakh,

                    SecondLastMonth = GetValue("RECOVERY_SECOND_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_SECOND_LAST_MONTH")) / Lakh,

                    NoOfTimeRescheduled = GetValue("NO_OF_TIMES_RESHEDULE") == null
                        ? null
                        : Convert.ToInt32(GetValue("NO_OF_TIMES_RESHEDULE")),
                    EffectiveDate = GetValue("EFFECTIVE_DT") == null
                        ? null
                        : Convert.ToDateTime(GetValue("EFFECTIVE_DT")),
                    InstallmentOverdueNo = GetValue("INSTALL_OVERDUE_NO") == null
                        ? null
                        : Convert.ToDecimal(GetValue("INSTALL_OVERDUE_NO")),
                    InstallmentOverdueAmount = GetValue("INSTALL_OVERDUE_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("INSTALL_OVERDUE_AMT")) / Lakh,

                    InstallmentAmount = GetValue("INSTALL_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("INSTALL_AMT")) / Lakh,
                    InstallFrequency = GetValue("INSTALL_FREQUENCY")?.ToString()


                };
            }).ToList();

            return result;

        }

        public async Task<IEnumerable<RecoveryPositionModel>> GetBranchWiseRecoveryPosition(string transDate, string branchId, int? optionFlag)
        {
            var param = new OracleDynamicParameters();
            //optionFlag = null;

            param.Add("ptrans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
            param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
            param.Add("poption", OracleDbType.Int32, ParameterDirection.Input, optionFlag);
            param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);

            // Stored procedure name with CMIS Reporting schema prefix.
            string spName = _appSettings.DbPrefixCmisReporting + "rsp_get_branch_ws_recovery_pos";


            var resultSet = _dbConnectionCmisReporting.Db
                .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();

            var result = resultSet.Select(row =>
            {
                var data = (IDictionary<string, object>)row;

                object? GetValue(string column)
                {
                    return data.TryGetValue(column, out var value)
                        && value != null
                        && value != DBNull.Value
                            ? value
                            : null;
                }

                return new RecoveryPositionModel
                {
                    Serial = GetValue("SERIAL") == null
                        ? null
                        : Convert.ToInt32(GetValue("SERIAL")),
                    BranchId = GetValue("BRANCH_ID")?.ToString(),
                    BranchNm = GetValue("BRANCH_NM")?.ToString(),
                    AccountNo = GetValue("ACCOUNT_NO")?.ToString(),
                    AccountTitle = GetValue("ACCOUNT_TITLE")?.ToString(),
                    ProductName = GetValue("PRODUCT_NM")?.ToString(),
                    ExpiryDate = GetValue("EXPIRY_DT") == null
                        ? null
                        : Convert.ToDateTime(GetValue("EXPIRY_DT")),
                    ClosingOsAmount = GetValue("CLOSING_OS_BAL_CCY") == null
                        ? null
                        : Convert.ToDecimal(GetValue("CLOSING_OS_BAL_CCY")) / Lakh,
                    InstallOverdueNo = GetValue("INSTALL_OVERDUE_NO") == null
                        ? null
                        : Convert.ToInt32(GetValue("INSTALL_OVERDUE_NO")),
                    ResheduleFlag = GetValue("RESHEDULE_FLAG")?.ToString(),

                    UpToCurrentMonth = GetValue("RECOVERY_CURRENT_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_MONTH")) / Lakh,

                    UpToCurrentYear = GetValue("RECOVERY_CURRENT_YEAR") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_CURRENT_YEAR")) / Lakh,

                    LastMonth = GetValue("RECOVERY_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_LAST_MONTH")) / Lakh,

                    SecondLastMonth = GetValue("RECOVERY_SECOND_LAST_MONTH") == null
                        ? null
                        : Convert.ToDecimal(GetValue("RECOVERY_SECOND_LAST_MONTH")) / Lakh

                };
            }).ToList();

            return result;
        }


        public async Task<IEnumerable<BranchWiseSuspensePositionModel>> GetBranchWiseSuspensePosition(string transDate,string branchId, int? optionFlag)
        {
            var param = new OracleDynamicParameters();

            param.Add("ptrans_date", OracleDbType.Varchar2,ParameterDirection.Input, transDate);
            param.Add("pbranch_id", OracleDbType.Varchar2,ParameterDirection.Input, branchId);
            param.Add("poption", OracleDbType.Int32, ParameterDirection.Input, optionFlag);
            param.Add("presult", OracleDbType.RefCursor,ParameterDirection.Output);

            string spName = _appSettings.DbPrefixCmisReporting +"rsp_get_branch_wise_suspense_pos";

            //var resultSet = _dbConnectionCmisReporting.Db
            //   .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();
            var resultSet = _dbConnectionCmisReporting.Db
                .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();

            //var resultSet = await _dbConnectionCmisReporting.Db.QueryAsync<BranchWiseSuspensePositionModel>(
            //    spName,
            //    param,
            //    commandType: CommandType.StoredProcedure
            //);


            var result = resultSet.Select(row =>
            {
                var data = (IDictionary<string, object>)row;

                object? GetValue(string column)
                {
                    return data.TryGetValue(column, out var value)
                        && value != null
                        && value != DBNull.Value
                            ? value
                            : null;
                }

                return new BranchWiseSuspensePositionModel
                {
                    Serial = Convert.ToInt32(GetValue("SERIAL")),
                    BranchId = GetValue("BRANCH_ID")?.ToString(),
                    BranchNm = GetValue("BRANCH_NM")?.ToString(),
                    AccountNo = GetValue("ACCOUNT_NO")?.ToString(),
                    AccountTitle = GetValue("ACCOUNT_TITLE")?.ToString(),
                    ClosingOsBalCcy = GetValue("CLOSING_OS_BAL_CCY") == null
                        ? null
                        : Convert.ToDecimal(GetValue("CLOSING_OS_BAL_CCY")) / Lakh,
                    ExpiryDt = GetValue("EXPIRY_DT") == null
                        ? null
                        : Convert.ToDateTime(GetValue("EXPIRY_DT")),
                    ClosingIntSusBalCcy = GetValue("CLOSING_INT_SUS_BAL_CCY") == null
                        ? null
                        : Convert.ToDecimal(GetValue("CLOSING_INT_SUS_BAL_CCY")) / Lakh
                };
            }).ToList();

            return result;
        }

        public async Task<IEnumerable<LoanDisbursementPositionModel>> GetLoanDisbursementPosition(string transDate, string branchId)
        {
            var param = new OracleDynamicParameters();

            param.Add("ptrans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
            param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
            param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);

            string spName = _appSettings.DbPrefixCmisReporting + "rsp_get_branch_ws_disbursement_pos";

            var resultSet = _dbConnectionCmisReporting.Db
                .Query<dynamic>(spName, param, commandType: CommandType.StoredProcedure).ToList();


            var result = resultSet.Select(row =>
            {
                var data = (IDictionary<string, object>)row;

                object? GetValue(string column)
                {
                    return data.TryGetValue(column, out var value)
                        && value != null
                        && value != DBNull.Value
                            ? value
                            : null;
                }

                return new LoanDisbursementPositionModel
                {
                    Serial = Convert.ToInt32(GetValue("SERIAL")),
                    BranchId = GetValue("BRANCH_ID")?.ToString(),
                    BranchName = GetValue("BRANCH_NM")?.ToString(),
                    AccountNo = GetValue("ACCOUNT_NO")?.ToString(),
                    AccountTitle= GetValue("ACCOUNT_TITLE")?.ToString(),
                    LoanType = GetValue("PRODUCT_NM")?.ToString(),
                    DisbursementDate = GetValue("DISBURSEMENT_DT") == null
                        ? null
                        : Convert.ToDateTime(GetValue("DISBURSEMENT_DT")),
                    DisbursementAmount = GetValue("DISBURSE_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("DISBURSE_AMT")) / Lakh,
                    LoanTenure = GetValue("LOAN_TENOR").ToString(),
                    ExpiryDate = GetValue("EXPIRY_DT") == null
                        ? null
                        : Convert.ToDateTime(GetValue("EXPIRY_DT")),
                    RepaymentFrequency = GetValue("INSTALL_FREQUENCY")?.ToString(),
                    EmiAmount = GetValue("INSTALL_AMT") == null
                        ? null
                        : Convert.ToDecimal(GetValue("INSTALL_AMT")) / Lakh,
                    MoratoriumMonth = Convert.ToInt32(GetValue("NO_OF_GRACE_PERIOD")),
                    ConvertedFromAnotherLoan = GetValue("CONVERTED_ACC")?.ToString() ?? "NO"
                };
            }).ToList();

            return result;
        }

        #endregion Details Part
    }
}
