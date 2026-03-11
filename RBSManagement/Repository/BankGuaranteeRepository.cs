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

        ///********************************************************************************************************************/
        //public List<get_bankGuarantee_info> getBankGuaranteeInfo()
        //{
        //    try
        //    {
        //        // ======================
        //        // 1? FETCH GUARANTEE INFO (CMIS)
        //        // ======================
        //        var param1 = new OracleDynamicParameters();
        //        param1.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spGuarantee = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_manual_bg_info";

        //        var guaranteeList = _dbConnectionCmis.Db
        //            .Query(spGuarantee, param1, commandType: CommandType.StoredProcedure)
        //            .ToList();


        //        // ======================
        //        // 2? FETCH BRANCH LIST (ULTIMUS)
        //        // ======================
        //        var param2 = new OracleDynamicParameters();
        //        param2.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spBranch = _appSettings.DbPrefixCmis + "pkg_mis_system.fsp_get_branch";

        //        var branchList = _dbConnection.Db
        //            .Query(spBranch, param2, commandType: CommandType.StoredProcedure)
        //            .Select(x => new
        //            {
        //                BRANCH_ID = x.BRANCH_ID?.ToString(),
        //                BRANCH_NAME = x.BRANCH_NM?.ToString()
        //            })
        //            .ToList();

        //        // ======================
        //        // 3 FETCH CUSTOMER LIST (ULTIMUS)
        //        // ======================

        //        var param3 = new OracleDynamicParameters();
        //        param3.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spCustomer = _appSettings.DbPrefixCmis + "pkg_mis_bg.get_customer_info";

        //        var customerList = _dbConnection.Db
        //            .Query(spCustomer, param3, commandType: CommandType.StoredProcedure)
        //            .Select(x => new
        //            {
        //                CUSTOMER_ID = x.CUSTOMER_ID?.ToString(),
        //                CUSTOMER_FULL_NM = x.CUSTOMER_FULL_NM?.ToString()
        //            })
        //            .ToList();

        //        // ======================
        //        // 4 FETCH CUSTOMER GROUP LIST (ULTIMUS)
        //        // ======================
        //        //pkg_mis_bg.get_customer_group_info
        //        var param4 = new OracleDynamicParameters();
        //        param4.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spCustomerGroup = _appSettings.DbPrefixCmis + "pkg_mis_bg.get_customer_group_info";

        //        var customerGroupList = _dbConnection.Db
        //            .Query(spCustomerGroup, param4, commandType: CommandType.StoredProcedure)
        //            .Select(x => new
        //            {
        //                GROUP_ID = x.GROUP_ID?.ToString(),
        //                GROUP_NM = x.GROUP_NM?.ToString()
        //            })
        //            .ToList();


        //        // ======================
        //        // 5 FETCH COUNTRY LIST (ULTIMUS)
        //        // ======================
        //        //pkg_mis_system.fsp_get_country
        //        var param5 = new OracleDynamicParameters();
        //        param5.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spCustomerCountry = _appSettings.DbPrefixCmis + "pkg_mis_system.fsp_get_country";

        //        var countryList = _dbConnection.Db
        //            .Query(spCustomerCountry, param5, commandType: CommandType.StoredProcedure)
        //            .Select(x => new
        //            {
        //                COUNTRY_ID = x.COUNTRY_ID?.ToString(),
        //                COUNTRY_NM = x.COUNTRY_NM?.ToString()
        //            })
        //            .ToList();

        //        // ======================
        //        // 6 FETCH GUARANTEE PRODUCT LIST (ULTIMUS)
        //        // ======================
        //        //pkg_mis_bg.fsp_get_bg_prd_info
        //        var param6 = new OracleDynamicParameters();
        //        param6.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spGuaranteePrd = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_bg_prd_info";

        //        var guaranteePrdList = _dbConnection.Db
        //            .Query(spGuaranteePrd, param6, commandType: CommandType.StoredProcedure)
        //            .Select(x => new
        //            {
        //                GUR_PRD_ID = x.GUR_PRD_ID?.ToString(),
        //                GUR_PRD_NM = x.GUR_PRD_NM?.ToString()
        //            })
        //            .ToList();

        //        // ======================
        //        // 7 FETCH GUARANTEE TYPE LIST (ULTIMUS)
        //        // ======================
        //        //pkg_mis_bg.fsp_get_bg_type_info
        //        var param7 = new OracleDynamicParameters();
        //        param7.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spGuaranteeType = _appSettings.DbPrefixCmis + "pkg_mis_bg.fsp_get_bg_type_info";

        //        var guaranteeTypeList = _dbConnection.Db
        //            .Query(spGuaranteeType, param7, commandType: CommandType.StoredProcedure)
        //            .Select(x => new
        //            {
        //                GUR_TYPE_ID = x.GUR_TYPE_ID?.ToString(),
        //                GUR_TYPE_NM = x.GUR_TYPE_NM?.ToString()
        //            })
        //            .ToList();

        //        // ======================
        //        // 8 FETCH CURRENCY LIST (ULTIMUS)
        //        // ======================
        //        //pkg_mis_system.fsp_get_currency
        //        var param8 = new OracleDynamicParameters();
        //        param8.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

        //        string spCurrency = _appSettings.DbPrefixCmis + "pkg_mis_system.fsp_get_currency";

        //        var currencyList = _dbConnection.Db
        //            .Query(spCurrency, param8, commandType: CommandType.StoredProcedure)
        //            .Select(x => new
        //            {
        //                CURRENCY_ID = x.CURRENCY_ID?.ToString(),
        //                CURRENCY_FULL_NM = x.CURRENCY_FULL_NM?.ToString()
        //            })
        //            .ToList();

        //        // ======================
        //        //  JOIN BOTH USING LINQ
        //        // ======================
        //        var finalList =
        //            (from g in guaranteeList
        //             join b in branchList
        //             on g.BRANCH_ID?.ToString() equals b.BRANCH_ID into gj
        //             from x in gj.DefaultIfEmpty()

        //             join c in customerList
        //             on g.APPL_CUST_ID?.ToString() equals c.CUSTOMER_ID into gc
        //             from customer in gc.DefaultIfEmpty()

        //             join cg in customerGroupList
        //             on g.APPL_CUST_GRP_ID?.ToString() equals cg.GROUP_ID into gcg
        //             from customerGroup in gcg.DefaultIfEmpty()

        //             join cu in countryList
        //             on g.BENF_CUST_COUNTRY?.ToString() equals cu.COUNTRY_ID into gco
        //             from country in gco.DefaultIfEmpty()

        //             join cgp in guaranteePrdList
        //             on g.GUR_PRD_ID?.ToString() equals cgp.GUR_PRD_ID into gcgp
        //             from guaranteePrd in gcgp.DefaultIfEmpty()

        //             join cgt in guaranteeTypeList
        //             on g.GUR_TYPE_ID?.ToString() equals cgt.GUR_TYPE_ID into gcgt
        //             from guaranteeType in gcgt.DefaultIfEmpty()

        //             join cc in currencyList
        //             on g.CURRENCY_ID?.ToString() equals cc.CURRENCY_ID into gcc
        //             from currency in gcc.DefaultIfEmpty()

        //             select new get_bankGuarantee_info
        //             {
        //                 guarantee_id = g.GUARANTEE_ID == null ? 0 : Convert.ToInt32(g.GUARANTEE_ID),
        //                 branch_id = g.BRANCH_ID?.ToString() ?? "",
        //                 branch_name = x?.BRANCH_NAME ?? "",

        //                 appl_cust_id = g.APPL_CUST_ID?.ToString() ?? "",
        //                 appl_cust_name = customer?.CUSTOMER_FULL_NM ?? "",

        //                 appl_cust_grp_id = g.APPL_CUST_GRP_ID?.ToString() ?? "",
        //                 appl_cust_grp_name = customerGroup?.GROUP_NM ?? "",

        //                 benf_name = g.BENF_NAME?.ToString() ?? "",
        //                 benf_cust_add = g.BENF_CUST_ADD?.ToString() ?? "",

        //                 benf_cust_country = g.BENF_CUST_COUNTRY?.ToString() ?? "",
        //                 benf_cust_country_name = country?.COUNTRY_NM ?? "",

        //                 gur_prd_id = g.GUR_PRD_ID?.ToString() ?? "",
        //                 gur_prd_name = guaranteePrd?.GUR_PRD_NM ?? "",

        //                 gur_type_id = g.GUR_TYPE_ID?.ToString() ?? "",
        //                 gur_type_name = guaranteeType?.GUR_TYPE_NM ?? "",

        //                 currency_id = g.CURRENCY_ID?.ToString() ?? "",
        //                 currency_name = currency?.CURRENCY_FULL_NM ?? "",

        //                 issue_date = (g.ISSUE_DATE as DateTime?)?.ToString("yyyy-MM-dd") ?? "",
        //                 exp_date = (g.EXP_DATE as DateTime?)?.ToString("yyyy-MM-dd") ?? "",
        //                 settlement_date = (g.SETTLEMENT_DATE as DateTime?)?.ToString("yyyy-MM-dd") ?? "",

        //                 issued_amount_ccy = g.ISSUED_AMOUNT_CCY == null ? 0 : Convert.ToDecimal(g.ISSUED_AMOUNT_CCY),
        //                 issued_amount_lcy = g.ISSUED_AMOUNT_LCY == null ? 0 : Convert.ToDecimal(g.ISSUED_AMOUNT_LCY),
        //                 liability_issued = g.LIABILITY_ISSUED == null ? 0 : Convert.ToDecimal(g.LIABILITY_ISSUED),
        //                 liability_reversed = g.LIABILITY_REVERSED == null ? 0 : Convert.ToDecimal(g.LIABILITY_REVERSED),
        //                 margin_paid_amt = g.MARGIN_PAID_AMT == null ? 0 : Convert.ToDecimal(g.MARGIN_PAID_AMT),
        //                 refunded_margin_amt = g.REFUNDED_MARGIN_AMT == null ? 0 : Convert.ToDecimal(g.REFUNDED_MARGIN_AMT),

        //                 make_by = g.MAKE_BY?.ToString() ?? ""
        //             })
        //             .ToList();

        //        return finalList;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error fetching Bank Guarantee data: " + ex.Message);
        //    }
        //}
        ///********************************************************************************************************************/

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
            //var result = new QueryResult();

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
            //throw new NotImplementedException();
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
