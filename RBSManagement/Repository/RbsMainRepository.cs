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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository
{
    public class RbsMainRepository : IRbsMainRepository
    {
        private readonly DatabaseContextReadOnly2 _dbConnectionSeblmis;
        private readonly DatabaseContextReadOnly3 _dbConnectionCmis;
        QueryResult queryResults = new();
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;

        public RbsMainRepository(IConfiguration configuration,
            DatabaseContextReadOnly2 dbConnectionSeblmis, DatabaseContextReadOnly3 dbConnectionCmis, IOptions<AppSettings> appSettings, IGetLogedInUserInfo getLogedInUserInfo)
        {
            _dbConnectionSeblmis = dbConnectionSeblmis;
            _dbConnectionCmis = dbConnectionCmis;
            _appSettings = appSettings.Value;
            _configuration = configuration;
            _getLogedInUserInfo = getLogedInUserInfo;
            queryResults = new QueryResult();
        }
        /********************************************************************************************************************/
        public List<rbs_rpt_cntrl_item> getRbsRptCntrlItem()
        {
            List<rbs_rpt_cntrl_item> CntrlItemsList = new List<rbs_rpt_cntrl_item>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_rpt_rbs_sheet";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    rbs_rpt_cntrl_item cntrlItemInfo = new rbs_rpt_cntrl_item();
                    cntrlItemInfo.item_value = result.SHEET_ID.ToString();
                    cntrlItemInfo.item_text = result.SHEET_NM.ToString();
                    CntrlItemsList.Add(cntrlItemInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return CntrlItemsList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<rbs_rpt_cntrl_item> getRptRbsTemplate()
        {
            List<rbs_rpt_cntrl_item> CntrlItemsList = new List<rbs_rpt_cntrl_item>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_rpt_rbs_template";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    rbs_rpt_cntrl_item cntrlItemInfo = new rbs_rpt_cntrl_item();
                    cntrlItemInfo.item_value = result.TEMPLATE_ID.ToString();
                    cntrlItemInfo.item_text = result.TEMPLATE_NM.ToString();
                    CntrlItemsList.Add(cntrlItemInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return CntrlItemsList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<get_rbs_cb_report_info> getRbsCbReportDataList(string transDate, int templateId, int sheetId)
        {
            List<get_rbs_cb_report_info> reportList = new List<get_rbs_cb_report_info>();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("ptrans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
                param.Add("ptemplate_id", OracleDbType.Int32, ParameterDirection.Input, templateId);
                param.Add("psheet_id", OracleDbType.Int32, ParameterDirection.Input,
                                 sheetId == 0 ? (object)DBNull.Value : sheetId);
                param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);

                string loggedInDeptId = _getLogedInUserInfo.getLogedInUserInfo()._dept_id;
                string spName = _appSettings.DbPrefixCmis + "pkg_rbs_reporting.rsp_rbs_main";
                var resultSet = _dbConnectionCmis.Db.Query(spName, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in resultSet)
                {
                    get_rbs_cb_report_info info = new get_rbs_cb_report_info();

                    if (templateId == 1 && sheetId == 5)
                    {
                        info.TemplateId = templateId;
                        info.SheetId = sheetId;

                        info.FieldId = result.FIELD_ID == null ? 0 : Convert.ToInt32(result.FIELD_ID);

                        info.CoaLevel1 = result.COA_LEVEL_1?.ToString() ?? string.Empty;
                        info.CoaLevel2 = result.COA_LEVEL_2?.ToString() ?? string.Empty;
                        info.CoaLevel3 = result.COA_LEVEL_3?.ToString() ?? string.Empty;
                        info.CoaLevel4 = result.COA_LEVEL_4?.ToString() ?? string.Empty;

                        info.CoaLevel5 = result.COA_LEVEL_5?.ToString() ?? string.Empty;
                        info.CoaLevel6 = result.COA_LEVEL_6?.ToString() ?? string.Empty;
                        info.CoaLevel7 = result.COA_LEVEL_7?.ToString() ?? string.Empty;

                        info.Amount = result.AMOUNT == null ? 0 : Convert.ToDecimal(result.AMOUNT);
                        info.Explanation = result.EXPLANATION?.ToString() ?? string.Empty;
                        info.Notes = result.NOTES?.ToString() ?? string.Empty;

                        info.CoaId = result.COA_ID == null ? 0 : Convert.ToInt32(result.COA_ID);
                        info.SysGenFlag = result.SYS_GEN_FLAG == null ? 0 : Convert.ToInt32(result.SYS_GEN_FLAG);
                        info.EnableFlag = result.ENABLE_FLAG == null ? 0 : Convert.ToInt32(result.ENABLE_FLAG);


                        info.EmpDeptId = result.EMP_DEPT_ID?.ToString();
                        // Compare and return true/false
                        info.IsDeptMatched = loggedInDeptId?.Trim() == info.EmpDeptId?.Trim();
                    }
                    else if (templateId == 1 && (sheetId == 8 || sheetId == 10))
                    {
                        info.TemplateId = templateId;
                        info.SheetId = sheetId;

                        info.FieldId = result.FIELD_ID == null ? 0 : Convert.ToInt32(result.FIELD_ID);

                        info.CoaLevel1 = result.COA_LEVEL_1?.ToString() ?? string.Empty;
                        info.CoaLevel2 = result.COA_LEVEL_2?.ToString() ?? string.Empty;
                        info.CoaLevel3 = result.COA_LEVEL_3?.ToString() ?? string.Empty;

                        info.Amount = result.AMOUNT == null ? 0 : Convert.ToDecimal(result.AMOUNT);
                        info.Explanation = result.EXPLANATION?.ToString() ?? string.Empty;
                        info.Notes = result.NOTES?.ToString() ?? string.Empty;

                        info.CoaId = result.COA_ID == null ? 0 : Convert.ToInt32(result.COA_ID);
                        info.SysGenFlag = result.SYS_GEN_FLAG == null ? 0 : Convert.ToInt32(result.SYS_GEN_FLAG);
                        info.EnableFlag = result.ENABLE_FLAG == null ? 0 : Convert.ToInt32(result.ENABLE_FLAG);


                        info.EmpDeptId = result.EMP_DEPT_ID?.ToString();
                        // Compare and return true/false
                        info.IsDeptMatched = loggedInDeptId?.Trim() == info.EmpDeptId?.Trim();
                    }
                    else if (templateId == 4)
                    {
                        info.TemplateId = templateId;

                        info.FieldId = result.FIELD_ID == null ? 0 : Convert.ToInt32(result.FIELD_ID);

                        info.CoaLevel1 = result.COA_LEVEL_1?.ToString() ?? string.Empty;
                        info.CoaLevel2 = result.COA_LEVEL_2?.ToString() ?? string.Empty;


                        info.Amount = result.AMOUNT == null ? 0 : Convert.ToDecimal(result.AMOUNT);
                        info.Explanation = result.EXPLANATION?.ToString() ?? string.Empty;
                        info.Notes = result.NOTES?.ToString() ?? string.Empty;

                        info.CoaId = result.COA_ID == null ? 0 : Convert.ToInt32(result.COA_ID);
                        info.SysGenFlag = result.SYS_GEN_FLAG == null ? 0 : Convert.ToInt32(result.SYS_GEN_FLAG);
                        info.EnableFlag = result.ENABLE_FLAG == null ? 0 : Convert.ToInt32(result.ENABLE_FLAG);

                        info.EmpDeptId = result.EMP_DEPT_ID?.ToString();
                        // Compare and return true/false
                        info.IsDeptMatched = loggedInDeptId?.Trim() == info.EmpDeptId?.Trim();
                    }
                    else if (templateId == 2)
                    {
                        info.TemplateId = templateId;
                        info.EnableFlag = 1;

                        info.Serial = result.SL == null ? 0 : Convert.ToInt32(result.SL);
                        info.Name_Of_Group = result.NAME_OF_GROUP?.ToString() ?? string.Empty;
                        info.Name_Of_Depositor = result.NAME_OF_DEPOSITOR?.ToString() ?? string.Empty;
                        info.Onboarding_Date = result.ONBOARDING_DATE == null
                                    ? DateOnly.MinValue : DateOnly.FromDateTime(Convert.ToDateTime(result.ONBOARDING_DATE));
                        info.Cif = result.CIF == null ? 0 : Convert.ToInt32(result.CIF);
                        info.type_of_depositor = result.TYPE_OF_DEPOSITOR?.ToString() ?? string.Empty;
                        info.account_status = result.ACCOUNT_STATUS?.ToString() ?? string.Empty;
                        info.relationship_with_bank = result.RELATIONSHIP_WITH_BANK?.ToString() ?? string.Empty;
                        info.Current_Deposit = result.CURRENT_DEPOSIT == null ? 0 : Convert.ToDecimal(result.CURRENT_DEPOSIT);
                        info.Snd_Deposit = result.SND_DEPOSIT == null ? 0 : Convert.ToDecimal(result.SND_DEPOSIT);
                        info.Term_Deposit = result.TERM_DEPOSIT == null ? 0 : Convert.ToDecimal(result.TERM_DEPOSIT);
                        info.other_deposit = result.OTHER_DEPOSIT == null ? 0 : Convert.ToDecimal(result.OTHER_DEPOSIT);
                        info.Weighted_Avg_Int_Rate = result.WEIGHTED_AVG_INT_RATE == null ? 0 : Convert.ToDecimal(result.WEIGHTED_AVG_INT_RATE);
                        info.No_Of_Salary_Acc_Linked = result.NO_OF_SALARY_ACC_LINKED == null ? 0 : Convert.ToInt32(result.NO_OF_SALARY_ACC_LINKED);
                        info.Total_Deposit_By_Employees = result.TOTAL_DEPOSIT_BY_EMPLOYEES == null ? 0 : Convert.ToDecimal(result.TOTAL_DEPOSIT_BY_EMPLOYEES);

                        info.EmpDeptId = result.EMP_DEPT_ID?.ToString();
                        // Compare and return true/false
                        info.IsDeptMatched = loggedInDeptId?.Trim() == info.EmpDeptId?.Trim();

                    }
                    else
                    {
                        info.TemplateId = templateId;
                        info.SheetId = sheetId;

                        info.FieldId = result.FIELD_ID == null ? 0 : Convert.ToInt32(result.FIELD_ID);

                        info.CoaLevel1 = result.COA_LEVEL_1?.ToString() ?? string.Empty;
                        info.CoaLevel2 = result.COA_LEVEL_2?.ToString() ?? string.Empty;
                        info.CoaLevel3 = result.COA_LEVEL_3?.ToString() ?? string.Empty;
                        info.CoaLevel4 = result.COA_LEVEL_4?.ToString() ?? string.Empty;

                        info.Amount = result.AMOUNT == null ? 0 : Convert.ToDecimal(result.AMOUNT);
                        info.Explanation = result.EXPLANATION?.ToString() ?? string.Empty;
                        info.Notes = result.NOTES?.ToString() ?? string.Empty;

                        info.CoaId = result.COA_ID == null ? 0 : Convert.ToInt32(result.COA_ID);
                        info.SysGenFlag = result.SYS_GEN_FLAG == null ? 0 : Convert.ToInt32(result.SYS_GEN_FLAG);
                        info.EnableFlag = result.ENABLE_FLAG == null ? 0 : Convert.ToInt32(result.ENABLE_FLAG);


                        info.EmpDeptId = result.EMP_DEPT_ID?.ToString();
                        // Compare and return true/false
                        info.IsDeptMatched = loggedInDeptId?.Trim() == info.EmpDeptId?.Trim();

                    }
                    reportList.Add(info);
                    Console.WriteLine(reportList);

                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching RBS CB report data: " + ex.Message);
            }

            return reportList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public QueryResult UpdateRbsValue(int fieldId, string transDate, decimal amount, string? explanation)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_field_id", OracleDbType.Decimal, ParameterDirection.Input, fieldId);
                param.Add("p_trans_date", OracleDbType.Varchar2, ParameterDirection.Input, transDate);
                param.Add("p_amount", OracleDbType.Decimal, ParameterDirection.Input, amount);
                //param.Add("p_sys_gen_flag", OracleDbType.Decimal, ParameterDirection.Input, DBNull.Value);
                param.Add("p_explanation", OracleDbType.Varchar2, ParameterDirection.Input, explanation);
                param.Add("p_notes", OracleDbType.Varchar2, ParameterDirection.Input, DBNull.Value);
                param.Add("p_make_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._cbs_user_id);

                //param.Add("p_make_by", OracleDbType.Varchar2, ParameterDirection.Input, "rakibul5675");

                // Call stored procedures
                string query = "pkg_rbs_reporting.fsp_add_up_rbs_value";
                _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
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
        public List<rbs_rpt_cntrl_item> getRbsSheetByTemplateId(string template_id)
        {
            List<rbs_rpt_cntrl_item> CntrlItemsList = new List<rbs_rpt_cntrl_item>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_template_id", OracleDbType.Varchar2, ParameterDirection.Input, template_id);
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_rpt_rbs_sheet";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();


                foreach (var result in Resultset)
                {
                    rbs_rpt_cntrl_item cntrlItemInfo = new rbs_rpt_cntrl_item();
                    cntrlItemInfo.item_value = result.SHEET_ID.ToString();
                    cntrlItemInfo.item_text = result.SHEET_NM.ToString();
                    CntrlItemsList.Add(cntrlItemInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return CntrlItemsList;
        }
        /********************************************************************************************************************/
    }
}
