using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Globalization;


namespace AdminManagement.Repository
{
    public class BranchRepository : IBranchRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        QueryResult queryResults = new();
        public BranchRepository(IConfiguration configuration, DatabaseContextReadOnly dbConnection, IOptions<AppSettings> appSettings)
        {
            _dbConnection = dbConnection;
            _appSettings = appSettings.Value;
            _configuration = configuration;
        }

        /********************************************************************************************************************/
        public virtual List<cp_branch_info> getBranchByName(string name)
        {
            List<cp_branch_info> BranchInfoList = new List<cp_branch_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pbranch_name", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output); 
                string query = _appSettings.DbPrefix + "CP_Admin.get_branch_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_branch_info branchInfo = new cp_branch_info();
                    branchInfo.branch_id = result.BRANCH_ID.ToString();
                    branchInfo.branch_name = result.BRANCH_NAME.ToString();
                    branchInfo.branch_short_name = result.BRANCH_SHORT_NAME;
                    branchInfo.branch_open_date =result.BRANCH_OPEN_DT;
                    branchInfo.branch_closed_flag = result.BRANCH_CLOSED_FLAG;
                    branchInfo.branch_closed_date = result.BRANCH_CLOSED_DT;
                    branchInfo.address1 = result.ADDRESS1;
                    branchInfo.address2 = result.ADDRESS2;
                    branchInfo.thana_id = result.THANA_ID;
                    branchInfo.city_id = result.CITY_ID;
                    branchInfo.district_id = result.DISTRICT_ID;
                    branchInfo.state_id = result.STATE_ID;
                    branchInfo.country_id = result.COUNTRY_ID;
                    branchInfo.zip_code = result.ZIP_CODE;
                    branchInfo.mobile_no = result.MOBILE_NO;
                    branchInfo.phone_no = result.PHONE_NO;
                    branchInfo.fax = result.FAX;
                    branchInfo.email = result.EMAIL;
                    branchInfo.auth_status_id = result.AUTH_STATUS_ID;
                    branchInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        branchInfo.make_dt = DateTime.ParseExact(result.MAKE_DT, "dd/MM/yyyy", null);
                    branchInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.AUTH_1ST_DT != null)
                        branchInfo.auth_1st_dt = DateTime.ParseExact(result.AUTH_1ST_DT, "dd/MM/yyyy", null);
                    branchInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.AUTH_2ND_DT != null)
                        branchInfo.auth_2nd_dt = DateTime.ParseExact(result.AUTH_2ND_DT, "dd/MM/yyyy", null);
                    BranchInfoList.Add(branchInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return BranchInfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_branch_info> getBranchByID(string id)
        {
            string branch_id = string.Empty;
            List<cp_branch_info> BranchInfoList = new List<cp_branch_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pbranch_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_branch_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_branch_info branchInfo = new cp_branch_info();
                    branchInfo.branch_id = result.BRANCH_ID.ToString();
                    branchInfo.branch_name = result.BRANCH_NAME.ToString();
                    branchInfo.branch_short_name = result.BRANCH_SHORT_NAME;
                    branchInfo.branch_open_date = result.BRANCH_OPEN_DT;
                    if (result.BRANCH_OPEN_DT != null)
                        branchInfo.branch_open_date = result.BRANCH_OPEN_DT;
                    branchInfo.branch_closed_flag = result.BRANCH_CLOSED_FLAG;
                    if (result.BRANCH_CLOSED_DATE != null)
                        branchInfo.branch_closed_date = result.BRANCH_CLOSED_DT;
                    branchInfo.address1 = result.ADDRESS1;
                    branchInfo.address2 = result.ADDRESS2;
                    branchInfo.thana_id = result.THANA_ID;
                    branchInfo.city_id = result.CITY_ID;
                    branchInfo.district_id = result.DISTRICT_ID;
                    branchInfo.state_id = result.STATE_ID;
                    branchInfo.country_id = result.COUNTRY_ID;
                    branchInfo.zip_code = result.ZIP_CODE;
                    branchInfo.mobile_no = result.MOBILE_NO;
                    branchInfo.phone_no = result.PHONE_NO;
                    branchInfo.fax = result.FAX;
                    branchInfo.email = result.EMAIL;
                    branchInfo.auth_status_id = result.AUTH_STATUS_ID;
                    branchInfo.make_by = result.MAKE_BY;
                    branchInfo.make_dt = result.MAKE_DT;
                    branchInfo.auth_1st_by = result.AUTH_1ST_BY;
                    branchInfo.auth_1st_dt = result.AUTH_1ST_DT; 
                    branchInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    branchInfo.auth_2nd_dt = result.AUTH_2ND_DT; 
                    BranchInfoList.Add(branchInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return BranchInfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_branch_info> getBranchList()
        {
            string branch_id = string.Empty;
            List<cp_branch_info> BranchInfoList = new List<cp_branch_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pbranch_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_branch_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_branch_info branchInfo = new cp_branch_info();
                    branchInfo.branch_id = result.BRANCH_ID.ToString();
                    branchInfo.branch_name = result.BRANCH_NAME.ToString();
                    branchInfo.branch_short_name = result.BRANCH_SHORT_NAME;
                    if (result.BRANCH_OPEN_DT != null)
                        branchInfo.branch_open_date = result.BRANCH_OPEN_DT;
                    branchInfo.branch_closed_flag = result.BRANCH_CLOSED_FLAG;
                    if (result.BRANCH_CLOSED_DATE != null)
                        branchInfo.branch_closed_date = result.BRANCH_CLOSED_DT;
                    branchInfo.address1 = result.ADDRESS1;
                    branchInfo.address2 = result.ADDRESS2;
                    branchInfo.thana_id = result.THANA_ID;
                    branchInfo.city_id = result.CITY_ID;
                    branchInfo.district_id = result.DISTRICT_ID;
                    branchInfo.state_id = result.STATE_ID;
                    branchInfo.country_id = result.COUNTRY_ID;
                    branchInfo.zip_code = result.ZIP_CODE;
                    branchInfo.mobile_no = result.MOBILE_NO;
                    branchInfo.phone_no = result.PHONE_NO;
                    branchInfo.fax = result.FAX;
                    branchInfo.email = result.EMAIL;
                    branchInfo.auth_status_id = result.AUTH_STATUS_ID;
                    branchInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        branchInfo.make_dt = result.MAKE_DT;
                    branchInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.AUTH_1ST_DT != null)
                        branchInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    branchInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.AUTH_2ND_DT != null)
                        branchInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    BranchInfoList.Add(branchInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return BranchInfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult createUpdateBranch(cp_branch_info branchInfo)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.branch_id);
                param.Add("pbranch_name", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.branch_name);
                param.Add("pbranch_short_name", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.branch_short_name);
                param.Add("pbranch_open_dt", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.branch_open_date);
                param.Add("pbranch_closed_flag", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.branch_closed_flag);
                param.Add("pbranch_closed_dt", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.branch_closed_date);
                param.Add("paddress1", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.address1);
                param.Add("paddress2", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.address2);
                param.Add("pthana_id", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.thana_id);
                param.Add("pcity_id", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.city_id);
                param.Add("pdistrict_id", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.district_id);
                param.Add("pstate_id", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.state_id);
                param.Add("pcountry_id", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.country_id);
                param.Add("pzip_code", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.zip_code);
                param.Add("pmobile_no", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.mobile_no);
                param.Add("pphone_no", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.phone_no);
                param.Add("pfax", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.fax);
                param.Add("pemail", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.email);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.make_by);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.auth_1st_dt); //Convert.ToDateTime(branchInfo.auth_1st_dt.ToString(), CultureInfo.InvariantCulture)); 
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, branchInfo.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = "cpoint.CP_Admin.create_update_branch_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult deleteBranchById(string id, string make_by)
        {
            string branch_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pbranch_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, make_by);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_branch_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult deleteBranchByName(string name, string make_by)
        {
            string branch_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pbranch_name", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, make_by);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_branch_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/
    }
}
