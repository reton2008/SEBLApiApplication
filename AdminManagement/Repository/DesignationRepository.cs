using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Repository
{
    public class DesignationRepository : IDesignationRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IConfiguration _configuration;
        private readonly AppSettings _appSettings;
        QueryResult queryResults = new();
        public DesignationRepository(IConfiguration configuration, DatabaseContextReadOnly dbConnection, IOptions<AppSettings> appSettings)
        {
            _dbConnection = dbConnection;
            _configuration = configuration;
            _appSettings = appSettings.Value;
        }

        /********************************************************************************************************************/
        public virtual List<cp_employee_designation> getDesignationByName(string name)
        {
            string deparmemnt_id = string.Empty;
            List<cp_employee_designation> DeginfoList = new List<cp_employee_designation>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pname", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_designation_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_employee_designation degInfo = new cp_employee_designation();
                    degInfo.id = result.ID.ToString();
                    degInfo.designation_name = result.DESIGNATION_NAME.ToString();
                    degInfo.short_name = result.SHORT_NAME;
                    degInfo.grade = Convert.ToInt32(result.GRADE);
                    degInfo.auth_status_id = result.AUTH_STATUS_ID;
                    degInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        degInfo.make_dt = result.MAKE_DT;
                    degInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.MAKE_DT != null)
                        degInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    degInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.MAKE_DT != null)
                        degInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    DeginfoList.Add(degInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return DeginfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_employee_designation> getDesignationByID(string id)
        {
            string deparmemnt_id = string.Empty;
            List<cp_employee_designation> DeginfoList = new List<cp_employee_designation>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pname", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_designation_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_employee_designation degInfo = new cp_employee_designation();
                    degInfo.id = result.ID.ToString();
                    degInfo.designation_name = result.DESIGNATION_NAME.ToString();
                    degInfo.short_name = result.SHORT_NAME;
                    degInfo.grade = Convert.ToInt32(result.GRADE);
                    degInfo.auth_status_id = result.AUTH_STATUS_ID;
                    degInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        degInfo.make_dt = result.MAKE_DT;
                    degInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.MAKE_DT != null)
                        degInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    degInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.MAKE_DT != null)
                        degInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    DeginfoList.Add(degInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return DeginfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_employee_designation> getDesignationList()
        {
            string deparmemnt_id = string.Empty;
            List<cp_employee_designation> DeginfoList = new List<cp_employee_designation>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pname", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_designation_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_employee_designation degInfo = new cp_employee_designation();
                    degInfo.id = result.ID.ToString();
                    degInfo.designation_name = result.DESIGNATION_NAME.ToString();
                    degInfo.short_name = result.SHORT_NAME;
                    degInfo.grade = Convert.ToInt32(result.GRADE);
                    degInfo.auth_status_id = result.AUTH_STATUS_ID;
                    degInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        degInfo.make_dt = result.MAKE_DT;
                    degInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.AUTH_1ST_DT != null)
                        degInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    degInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.AUTH_2ND_DT != null)
                        degInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    DeginfoList.Add(degInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return DeginfoList;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult createUpdateDesignation(cp_employee_designation departmentInfo)
        {
            string designation_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.id);
                param.Add("pdesignation_name", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.designation_name);
                param.Add("pshort_name", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.short_name);
                param.Add("pgrade", OracleDbType.Int32, ParameterDirection.Input, departmentInfo.grade);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.make_by);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_update_designation_info";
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
        public QueryResult deleteDesignationById(string id, string make_by)
        {
            string designation_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pdesignation_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, make_by);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_designation_info";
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
        public QueryResult deleteDesignationByName(string name, string make_by)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pdesignation_name", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, make_by);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_designation_info";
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
