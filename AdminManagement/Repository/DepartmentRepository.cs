using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using AuthorizationManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using CommonLibrary.Repository;
using CommonLibrary.Repository.IRepository;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AdminManagement.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IAuthorizationRepository _authorizationRepository;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        QueryResult queryResults = new();
        public DepartmentRepository(IConfiguration configuration, 
            DatabaseContextReadOnly dbConnection, 
            IOptions<AppSettings> appSettings, 
            IAuthorizationRepository authorizationRepository,
            IGetLogedInUserInfo getLogedInUserInfo)
        {            
            _configuration = configuration;
            _dbConnection = dbConnection;
            _authorizationRepository = authorizationRepository;
            _appSettings = appSettings.Value;
            _getLogedInUserInfo = getLogedInUserInfo;
        }

        /********************************************************************************************************************/
        public virtual List<cp_department_info> getDepartmentByName(string name)
        {
            string deparmemnt_id = string.Empty;
            List<cp_department_info> DepInfoList = new List<cp_department_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pname", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output); 
                string query = _appSettings.DbPrefix + "CP_Admin.get_department_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_department_info depInfo = new cp_department_info();
                    depInfo.id = result.ID.ToString();
                    depInfo.department_name = result.DEPARTMENT_NAME.ToString();
                    depInfo.short_name = result.SHORT_NAME;
                    depInfo.email = result.EMAIL;
                    depInfo.auth_status_id = result.AUTH_STATUS_ID;
                    depInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        depInfo.make_dt = result.MAKE_DT;
                    depInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.AUTH_1ST_BY != null)
                        depInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    depInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.AUTH_2ND_DT != null)
                        depInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    DepInfoList.Add(depInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return DepInfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_department_info> getDepartmentByID(string id)
        {
            string deparmemnt_id = string.Empty;
            List<cp_department_info> DepInfoList = new List<cp_department_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pname", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_department_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_department_info depInfo = new cp_department_info();
                    depInfo.id = result.ID.ToString();
                    depInfo.department_name = result.DEPARTMENT_NAME.ToString();
                    depInfo.short_name = result.SHORT_NAME;
                    depInfo.email = result.EMAIL;
                    depInfo.auth_status_id = result.AUTH_STATUS_ID;
                    depInfo.make_by = result.MAKE_BY;
                    if(result.MAKE_DT != null)
                        depInfo.make_dt = result.MAKE_DT;
                    depInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.AUTH_1ST_DT != null)
                        depInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    depInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.AUTH_2ND_DT != null)
                        depInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    DepInfoList.Add(depInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return DepInfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_department_info> getDepartmentList()
        {
            string deparmemnt_id = string.Empty;
            List<cp_department_info> DepInfoList = new List<cp_department_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pname", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_department_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_department_info depInfo = new cp_department_info();
                    depInfo.id = result.ID;
                    depInfo.department_name = result.DEPARTMENT_NAME;
                    depInfo.short_name = result.SHORT_NAME;
                    depInfo.email = result.EMAIL;
                    depInfo.auth_status_id = result.AUTH_STATUS_ID;
                    depInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        depInfo.make_dt = result.MAKE_DT;
                    depInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.AUTH_1ST_DT != null)
                        depInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    depInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.AUTH_2ND_DT != null)
                        depInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    DepInfoList.Add(depInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return DepInfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult createUpdateDepartment(cp_department_info departmentInfo)
        {
            List<cp_department_info> DepInfoList = new List<cp_department_info>();
            try
            {
                if (string.IsNullOrEmpty(departmentInfo.id))
                {
                    #region Oracle Access
                    var param = new OracleDynamicParameters();
                    param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.id);
                    param.Add("pdepartment_name", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.department_name);
                    param.Add("pshort_name", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.short_name);
                    param.Add("pemail", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.email);
                    param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                    param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, "atikur.rahaman");// _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                    param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                    param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_1st_by);
                    param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_1st_dt);
                    param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_2nd_by);
                    param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_2nd_dt);
                    param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                    param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                    param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                    string query = _appSettings.DbPrefix + "CP_Admin.create_update_department_info";
                    var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                    queryResults.error_msg = param.Get<string>("perrmsg");
                    queryResults.status_code = param.Get<string>("pstatuscode");
                    queryResults.result_id = param.Get<string>("presult");
                    queryResults.result_guid = departmentInfo.department_name;
                    departmentInfo.id = param.Get<string>("presult");
                    #endregion Oracle Access
                }
                else if(!string.IsNullOrEmpty(departmentInfo.id))
                {                 
                    departmentInfo.last_action = "EDT";
                    queryResults.status_code = GlobalConstants.c_status_update.ToString();
                    queryResults.result_id = _authorizationRepository.get_rowid_by_table_name_column(departmentInfo.table_name, departmentInfo.primary_table_column, departmentInfo.id).result_id;
                    queryResults.result_guid = departmentInfo.department_name;
                }
                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(departmentInfo, queryResults);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult deleteDepartById(string id)
        {
            string deparmemnt_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pdepartment_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_department_info";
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
        public QueryResult deleteDepartByName(string name)
        {
            string deparmemnt_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pdepartment_name", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_department_info";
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
