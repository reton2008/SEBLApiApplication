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
    public class BankGuaranteeRepository : IBankGuaranteeRepository
    {
        //private readonly DatabaseContextReadOnly2 _dbConnection;
        private readonly DatabaseContextReadOnly3 _dbConnectionCmis;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        QueryResult queryResults = new();

        public BankGuaranteeRepository(IConfiguration configuration,
            DatabaseContextReadOnly3 dbConnectionCmis, IOptions<AppSettings> appSettings, IGetLogedInUserInfo getLogedInUserInfo)
        {

            _dbConnectionCmis = dbConnectionCmis;
            _appSettings = appSettings.Value;
            _configuration = configuration;
            _getLogedInUserInfo = getLogedInUserInfo;
            queryResults = new QueryResult();

        }

        /********************************************************************************************************************/
        public List<bg_branch_info> getBranchInfoList()
        {
            string branch_id = string.Empty;
            List<bg_branch_info> BranchInfoList = new List<bg_branch_info>();
            try
            {
                var param = new OracleDynamicParameters();
                //param.Add("presult", OracleDbType.RefCursor, ParameterDirection.Output);
                // IN parameter (can be null)
                param.Add("pbranch_id",
                          value: null,
                          oracleDbType: OracleDbType.Varchar2,
                          direction: ParameterDirection.Input);

                // OUT parameters
                param.Add("perrorcode",
                          oracleDbType: OracleDbType.Int32,
                          direction: ParameterDirection.Output);

                param.Add("perrormsg",
                          oracleDbType: OracleDbType.Varchar2,
                          size: 4000,
                          direction: ParameterDirection.Output);

                param.Add("presult",
                          oracleDbType: OracleDbType.RefCursor,
                          direction: ParameterDirection.Output);

                string query = _appSettings.DbPrefixCmis + "pkg_mis_system.fsp_get_branch";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_branch_info branchInfo = new bg_branch_info();

                    branchInfo.branch_id = result.BRANCH_ID.ToString();
                    branchInfo.branch_name = result.BRANCH_NM.ToString();
                    branchInfo.service_type_id = result.SERVICE_TYPE_ID.ToString();
                    BranchInfoList.Add(branchInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return BranchInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_customer_info> getCustomerInfoList()
        {

            string branch_id = string.Empty;
            List<bg_customer_info> CustomerInfoList = new List<bg_customer_info>();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.get_customer_info";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_customer_info branchInfo = new bg_customer_info();
                    branchInfo.customer_id = result.CUSTOMER_ID.ToString();
                    branchInfo.customer_name = result.CUSTOMER_FULL_NM.ToString();
                    CustomerInfoList.Add(branchInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return CustomerInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_customer_info> getCustomerByID(string id)
        {

            List<bg_customer_info> CustomerInfo = new List<bg_customer_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pcustomer_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_customer.fsp_get_customer_by_id";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_customer_info customerInfo = new bg_customer_info();
                    customerInfo.customer_id = result.CUSTOMER_ID.ToString();
                    customerInfo.customer_name = result.CUSTOMER_FULL_NM.ToString();
                    CustomerInfo.Add(customerInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return CustomerInfo;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/

        public List<bg_customer_group_info> getCustomerGroupInfoList()
        {
            string branch_id = string.Empty;
            List<bg_customer_group_info> CustomerGroupInfoList = new List<bg_customer_group_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.get_customer_group_info";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_customer_group_info branchInfo = new bg_customer_group_info();
                    branchInfo.group_id = result.GROUP_ID.ToString();
                    branchInfo.group_name = result.GROUP_NM.ToString();
                    CustomerGroupInfoList.Add(branchInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return CustomerGroupInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_customer_group_info> getCustomerGroupByID(string id)
        {

            List<bg_customer_group_info> CustomerGroupInfo = new List<bg_customer_group_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pcustomer_group_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_customer.fsp_get_customer_group_by_id";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_customer_group_info customerGroupInfo = new bg_customer_group_info();
                    customerGroupInfo.group_id = result.GROUP_ID.ToString();
                    customerGroupInfo.group_name = result.GROUP_NM.ToString();
                    CustomerGroupInfo.Add(customerGroupInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return CustomerGroupInfo;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_country_info> getCustomerCountryInfoList()
        {
            string branch_id = string.Empty;
            List<bg_country_info> CountryInfoList = new List<bg_country_info>();
            try
            {
                var param = new OracleDynamicParameters();
                // IN parameter (NULL means all countries)
                param.Add("pcountry_id",
                          value: null,
                          oracleDbType: OracleDbType.Int32,
                          direction: ParameterDirection.Input);

                // OUT ref cursor 
                param.Add("presult_set_cur",
                          oracleDbType: OracleDbType.RefCursor,
                          direction: ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_system.fsp_get_country";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_country_info countryInfo = new bg_country_info();
                    countryInfo.country_id = result.COUNTRY_ID.ToString();
                    countryInfo.country_name = result.COUNTRY_NM.ToString();
                    CountryInfoList.Add(countryInfo);
                }


            }
            catch (Exception)
            {

                throw;
            }
            return CountryInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_guarantee_prd_info> getGuaranteePrdInfoList()
        {
            string branch_id = string.Empty;
            List<bg_guarantee_prd_info> GuaranteePrdInfoList = new List<bg_guarantee_prd_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_bg_prd_info";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_guarantee_prd_info guaranteePrdInfo = new bg_guarantee_prd_info();
                    guaranteePrdInfo.gur_prd_id = result.GUR_PRD_ID.ToString();
                    guaranteePrdInfo.gur_prd_name = result.GUR_PRD_NM.ToString();
                    GuaranteePrdInfoList.Add(guaranteePrdInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return GuaranteePrdInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_guarantee_prd_info> GetGuaranteePrdTypeInfoListByServiceType(string serviceType)
        {
            List<bg_guarantee_prd_info> guaranteePrdTypeInfoList = new List<bg_guarantee_prd_info>();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_service_type", OracleDbType.Varchar2, ParameterDirection.Input, serviceType);
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);


                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_bg_prd_info";

                var resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in resultset)
                {
                    var info = new bg_guarantee_prd_info
                    {
                        gur_prd_id = result.GUR_PRD_ID.ToString(),
                        gur_prd_name = result.GUR_PRD_NM.ToString()
                    };
                    guaranteePrdTypeInfoList.Add(info);
                }
            }
            catch (Exception ex)
            {

                throw;
            }

            return guaranteePrdTypeInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_guarantee_prd_type_info> getGuaranteeTypeInfoList()
        {
            string branch_id = string.Empty;
            List<bg_guarantee_prd_type_info> GuaranteePrdTypeInfoList = new List<bg_guarantee_prd_type_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_bg_type_info";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_guarantee_prd_type_info guaranteePrdTypeInfo = new bg_guarantee_prd_type_info();
                    guaranteePrdTypeInfo.gur_type_id = result.GUR_TYPE_ID.ToString();
                    guaranteePrdTypeInfo.gur_type_name = result.GUR_TYPE_NM.ToString();
                    GuaranteePrdTypeInfoList.Add(guaranteePrdTypeInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return GuaranteePrdTypeInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_guarantee_prd_type_info> getGuaranteePrdTypeInfoListByProductId(string prd_id)
        {
            string branch_id = string.Empty;
            List<bg_guarantee_prd_type_info> GuaranteePrdTypeInfoList = new List<bg_guarantee_prd_type_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_prd_id", OracleDbType.Varchar2, ParameterDirection.Input, prd_id);
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_bg_type_info";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_guarantee_prd_type_info guaranteePrdTypeInfo = new bg_guarantee_prd_type_info();
                    guaranteePrdTypeInfo.gur_type_id = result.GUR_TYPE_ID.ToString();
                    guaranteePrdTypeInfo.gur_type_name = result.GUR_TYPE_NM.ToString();
                    GuaranteePrdTypeInfoList.Add(guaranteePrdTypeInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return GuaranteePrdTypeInfoList;
        }

        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<bg_currency_info> getCurrencyInfoList()
        {
            string branch_id = string.Empty;
            List<bg_currency_info> CurrencyInfoList = new List<bg_currency_info>();
            try
            {
                var param = new OracleDynamicParameters();
                // IN parameter (NULL = all currencies)
                param.Add("pcurrency_id",
                          value: null,
                          oracleDbType: OracleDbType.Int32,
                          direction: ParameterDirection.Input);

                // OUT ref cursor (must match Oracle name)
                param.Add("presult_set_cur",
                          oracleDbType: OracleDbType.RefCursor,
                          direction: ParameterDirection.Output);
                string query = _appSettings.DbPrefixCmis + "pkg_mis_system.fsp_get_currency";
                var Resultset = _dbConnectionCmis.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    bg_currency_info currencyInfo = new bg_currency_info();
                    currencyInfo.currency_id = result.CURRENCY_ID.ToString();
                    currencyInfo.currency_name = result.CURRENCY_FULL_NM.ToString();
                    CurrencyInfoList.Add(currencyInfo);
                }

            }
            catch (Exception)
            {

                throw;
            }
            return CurrencyInfoList;
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public List<get_bankGuarantee_info> getBankGuaranteeDataList()
        {
            List<get_bankGuarantee_info> bankGuaranteeDataList = new List<get_bankGuarantee_info>();

            try
            {
                var param = new OracleDynamicParameters();
                string branchId = _getLogedInUserInfo.getLogedInUserInfo()?._branch_id ?? "0000";

                param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
                param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

                string spName = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_manual_bg_info";

                var resultSet = _dbConnectionCmis.Db.Query(spName, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in resultSet)
                {
                    get_bankGuarantee_info info = new get_bankGuarantee_info
                    {
                        guarantee_id = result.GUARANTEE_ID == null ? 0 : Convert.ToInt32(result.GUARANTEE_ID),
                        branch_id = result.BRANCH_ID?.ToString() ?? string.Empty,
                        branch_name = result.BRANCH_NAME?.ToString() ?? string.Empty,

                        appl_cust_id = result.APPL_CUST_ID?.ToString() ?? string.Empty,
                        appl_cust_name = result.CUSTOMER_FULL_NM?.ToString() ?? string.Empty,

                        appl_cust_grp_id = result.APPL_CUST_GRP_ID?.ToString() ?? string.Empty,
                        appl_cust_grp_name = result.GROUP_NM?.ToString() ?? string.Empty,

                        benf_name = result.BENF_NAME?.ToString() ?? string.Empty,
                        benf_cust_add = result.BENF_CUST_ADD?.ToString() ?? string.Empty,
                        benf_cust_country = result.BENF_CUST_COUNTRY?.ToString() ?? string.Empty,
                        benf_cust_country_name = result.COUNTRY_NM?.ToString() ?? string.Empty,

                        gur_prd_id = result.GUR_PRD_ID?.ToString() ?? string.Empty,
                        gur_prd_name = result.GUR_PRD_NM?.ToString() ?? string.Empty,
                        gur_type_id = result.GUR_TYPE_ID?.ToString() ?? string.Empty,
                        gur_type_name = result.GUR_TYPE_NM?.ToString() ?? string.Empty,

                        issue_date = (result.ISSUE_DATE as DateTime?)?.ToString("dd-MM-yyyy") ?? string.Empty,
                        exp_date = (result.EXP_DATE as DateTime?)?.ToString("dd-MM-yyyy") ?? string.Empty,
                        settlement_date = (result.SETTLEMENT_DATE as DateTime?)?.ToString("dd-MM-yyyy") ?? string.Empty,

                        currency_id = result.CURRENCY_ID?.ToString() ?? string.Empty,
                        currency_name = result.CURRENCY_FULL_NM?.ToString() ?? string.Empty,

                        issued_amount_ccy = result.ISSUED_AMOUNT_CCY == null ? 0 : Convert.ToDecimal(result.ISSUED_AMOUNT_CCY),
                        issued_amount_lcy = result.ISSUED_AMOUNT_LCY == null ? 0 : Convert.ToDecimal(result.ISSUED_AMOUNT_LCY),
                        outstanding = result.OUTSTANDING == null ? 0 : Convert.ToDecimal(result.OUTSTANDING),
                        liability_issued = result.LIABILITY_ISSUED == null ? 0 : Convert.ToDecimal(result.LIABILITY_ISSUED),
                        liability_reversed = result.LIABILITY_REVERSED == null ? 0 : Convert.ToDecimal(result.LIABILITY_REVERSED),
                        margin_paid_amt = result.MARGIN_PAID_AMT == null ? 0 : Convert.ToDecimal(result.MARGIN_PAID_AMT),
                        refunded_margin_amt = result.REFUNDED_MARGIN_AMT == null ? 0 : Convert.ToDecimal(result.REFUNDED_MARGIN_AMT),

                        make_by = result.MAKE_BY?.ToString() ?? string.Empty
                    };

                    bankGuaranteeDataList.Add(info);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching Bank Guarantee data: " + ex.Message);
            }

            return bankGuaranteeDataList;
        }

        /********************************************************************************************************************/

        /********************************************************************************************************************/
        public QueryResult createUpdateBankGuarantee(bankGuarantee_info bankGuaranteeInfo)
        {
            var queryResults = new QueryResult();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pguarantee_id", OracleDbType.Varchar2, ParameterDirection.Input, null);
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.branch_id);
                param.Add("pappl_cust_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.appl_cust_id);
                param.Add("pappl_cust_grp_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.appl_cust_grp_id);
                param.Add("pbenf_name", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.benf_name);
                param.Add("pbenf_cust_add", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.benf_cust_add);
                param.Add("pbenf_cust_country", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.benf_cust_country);
                param.Add("pgur_prd_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.gur_prd_id);
                param.Add("pgur_type_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.gur_type_id);
                param.Add("pissue_date", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.issue_date);
                param.Add("pexp_date", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.exp_date);
                param.Add("psettlement_date", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.settlement_date);
                param.Add("pcurrency_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.currency_id);
                param.Add("pissued_amount_ccy", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.issued_amount_ccy);
                param.Add("pissued_amount_lcy", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.issued_amount_lcy);
                param.Add("pliability_issued", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.liability_issued);
                param.Add("pmargin_paid_amt", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.margin_paid_amt);
                param.Add("psecurity_type_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.security_type);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._cbs_user_id);
                param.Add("puser_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._branch_id);

                //param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, "rakibul5675");
                //param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, "0001");

                // Call stored procedures
                string query = "pkg_mis_bg.fsp_add_up_manual_bg_reg";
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
        public QueryResult UpdateBankGuarantee(bankGuarantee_info bankGuaranteeInfo)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pguarantee_id", OracleDbType.Varchar2, ParameterDirection.Input, null);
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.branch_id);
                param.Add("pappl_cust_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.appl_cust_id);
                param.Add("pappl_cust_grp_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.appl_cust_grp_id);
                param.Add("pbenf_name", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.benf_name);
                param.Add("pbenf_cust_add", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.benf_cust_add);
                param.Add("pbenf_cust_country", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.benf_cust_country);
                param.Add("pgur_prd_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.gur_prd_id);
                param.Add("pgur_type_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.gur_type_id);
                param.Add("pissue_date", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.issue_date);
                param.Add("pexp_date", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.exp_date);
                param.Add("psettlement_date", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.settlement_date);
                param.Add("pcurrency_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.currency_id);
                param.Add("pissued_amount_ccy", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.issued_amount_ccy);
                param.Add("pissued_amount_lcy", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.issued_amount_lcy);
                param.Add("pliability_issued", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.liability_issued);
                param.Add("pmargin_paid_amt", OracleDbType.Decimal, ParameterDirection.Input, bankGuaranteeInfo.margin_paid_amt);
                param.Add("psecurity_type_id", OracleDbType.Varchar2, ParameterDirection.Input, bankGuaranteeInfo.security_type);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._cbs_user_id);
                param.Add("puser_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._branch_id);

                //param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, "rakibul5675");
                //param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, "0001");

                // Call stored procedures
                string query = "pkg_mis_bg.fsp_add_up_manual_bg_reg";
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
        public QueryResult DeleteBankGuarantee(decimal id)
        {
            var result = new QueryResult();

            try
            {
                var sql = @"
            UPDATE CMIS_CRP_GUARANTEE_INFO
            SET
                ACTIVE_FLAG = 0,
                MAKE_BY = :pmake_by,
                MAKE_DT = SYSDATE
            WHERE GUARANTEE_ID = :pguarantee_id";

                var param = new OracleDynamicParameters();
                param.Add("pguarantee_id", OracleDbType.Decimal, ParameterDirection.Input, id);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._cbs_user_id);

                //param.Add("pmake_by", OracleDbType.NVarchar2, ParameterDirection.Input, "rakibul5675");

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
        public Task<int> IsManualEntryNeeded()
        {
            string branchId = _getLogedInUserInfo.getLogedInUserInfo()?._branch_id ?? "0000";

            var param = new OracleDynamicParameters();
            param.Add("p_branch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchId);
            param.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

            string spName = _appSettings.DbPrefixCmis + "pkg_mis_bg.rsp_get_bg_gl_summary";

            var resultSet = _dbConnectionCmis.Db.Query(spName, param, commandType: CommandType.StoredProcedure).ToList();

            if (resultSet.Count > 0)
            {
                var row = resultSet[0];

                int isManualEntry = Convert.ToInt32(row.IS_MANUAL_ENTRY_NEEDED);
                return Task.FromResult(isManualEntry);
            }

            return Task.FromResult(0);
        }
        /********************************************************************************************************************/
    }
}
