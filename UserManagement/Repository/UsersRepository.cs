
using AdminManagement.Models;
using AuthorizationManagement.Repository;
using AuthorizationManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using cPointWebService.DTOs.Account;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using UserManagement.Models;
using UserManagement.Repository.IRepository;

namespace UserManagement.Repository
{
    public  class UsersRepository : IUsersRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        private readonly IAuthorizationRepository _authorizationRepository;
        public UsersRepository(IConfiguration configuration, 
            DatabaseContextReadOnly dbConnection, 
            IOptions<AppSettings> appSettings, 
            IGetLogedInUserInfo getLogedInUserInfo,
            IAuthorizationRepository authorizationRepository)

        {
            _dbConnection = dbConnection;
            _configuration = configuration;
            _appSettings = appSettings.Value;
            _getLogedInUserInfo = getLogedInUserInfo;
            _authorizationRepository = authorizationRepository;
        }

        /********************************************************************************************************************/
        public QueryResult assignUserDepartment(cp_department_info departmentInfo)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.permission_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.user_id);
                param.Add("pdepartment_id", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.id);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_status_id);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.make_dt);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_1st_dt); //Convert.ToDateTime(branchInfo.auth_1st_dt.ToString(), CultureInfo.InvariantCulture)); 
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, departmentInfo.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.assign_department_to_user";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = "Department Permission";
                queryResults.result_guid = departmentInfo.queue_id;
                departmentInfo.id = param.Get<string>("presult");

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
        public QueryResult assignUserDepartment(string permission_id, string UserId, string departmentId, string make_by,
            string _table_name, string _column_name, string _queue_id)
        {
            QueryResult queryResults = new QueryResult();
            cp_department_info departmentInfo = new cp_department_info
            {
                id = departmentId,
                permission_id = permission_id,
                user_id = UserId,
                auth_status_id = GlobalConstants.c_auth_status_unauthorized,
                make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name,
                make_dt = string.Empty,
                auth_1st_by = string.Empty,
                auth_1st_dt = string.Empty,
                auth_2nd_by = string.Empty,
                auth_2nd_dt = string.Empty,
                queue_id = _queue_id,
                table_name = _table_name,
                primary_table_column = _column_name,
            };
            queryResults = assignUserDepartment(departmentInfo);
            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult assignUserDesignation(cp_employee_designation employeeDesignation)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.permission_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.user_id);
                param.Add("pdesignation_id", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.id);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.auth_status_id);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.make_dt);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.auth_1st_dt); //Convert.ToDateTime(branchInfo.auth_1st_dt.ToString(), CultureInfo.InvariantCulture)); 
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, employeeDesignation.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.assign_designation_to_user";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = "Designation Permission";
                queryResults.result_guid = employeeDesignation.queue_id;
                employeeDesignation.id = param.Get<string>("presult");

                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(employeeDesignation, queryResults);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        public QueryResult assignUserDesignation(string permission_id, string UserId, string DesignationId, string make_by,
            string _table_name, string _column_name, string _queue_id)
        {
            QueryResult queryResults = new QueryResult();
            cp_employee_designation employeeDesignation = new cp_employee_designation
            {
                id = DesignationId,
                permission_id = permission_id,
                user_id = UserId,
                auth_status_id = GlobalConstants.c_auth_status_unauthorized,
                make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name,
                make_dt = string.Empty,
                auth_1st_by = string.Empty,
                auth_1st_dt = string.Empty,
                auth_2nd_by = string.Empty,
                auth_2nd_dt = string.Empty,
                queue_id = _queue_id,
                table_name = _table_name,
                primary_table_column = _column_name,
            };
            queryResults = assignUserDesignation(employeeDesignation);

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult assignUserModule(string permission_id, string UserId, string moduleId, string role_id, string make_by,
            string _table_name, string _column_name, string _queue_id)
        {
            QueryResult queryResults = new QueryResult();
            string action_status = string.Empty;

            if (!string.IsNullOrEmpty(permission_id))
                action_status = "EDT";
            else
                action_status = "ADD";

            cp_module_info ModuleInfo = new cp_module_info
            {
                module_id = moduleId,
                permission_id=permission_id,
                user_id = UserId,
                role_id = role_id,
                auth_status_id = GlobalConstants.c_auth_status_unauthorized,
                make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name,
                queue_id = _queue_id,
                last_action = action_status,
                table_name = "cp_user_module",
                primary_table_column = "permission_id",
            };
            queryResults = assignUserModule(ModuleInfo);

            return queryResults;
        }
        public QueryResult removeUserModule(string permission_id, string UserId, string moduleId, string role_id, string make_by,
            string _table_name, string _column_name, string _queue_id)
        {
            QueryResult queryResults = new QueryResult();
            cp_module_info ModuleInfo = new cp_module_info
            {
                module_id = moduleId,
                permission_id = permission_id,
                user_id = UserId,
                role_id = role_id,
                auth_status_id = GlobalConstants.c_auth_status_unauthorized,
                make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name,
                queue_id = _queue_id,
                last_action = "DEL",
                table_name = "cp_user_module",
                primary_table_column = "permission_id",
            };
            queryResults = assignUserModule(ModuleInfo);

            return queryResults;
        }
        public QueryResult assignUserModule(cp_module_info moduleInfo)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.permission_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.user_id);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_id);
                param.Add("prole_id", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.role_id);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_status_id);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("plast_action", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.last_action);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.make_dt);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_1st_dt); //Convert.ToDateTime(branchInfo.auth_1st_dt.ToString(), CultureInfo.InvariantCulture)); 
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.assign_module_to_user";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = "Module Permission";
                queryResults.result_guid = moduleInfo.queue_id;
                moduleInfo.permission_id = param.Get<string>("presult");

                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(moduleInfo, queryResults);
                    queryResults = new QueryResult();
                }
                queryResults.status_code = param.Get<string>("pstatuscode");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult assignUserBranch(string permission_id, string UserId, string branchId, string make_by, string _table_name, 
            string _column_name, string _queue_id)
        {
            QueryResult queryResults = new QueryResult();
            cp_branch_info userBranch = new cp_branch_info
            {
                branch_id = branchId,
                permission_id = permission_id,
                user_id = UserId,
                auth_status_id = GlobalConstants.c_auth_status_unauthorized,
                make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name,
                make_dt = string.Empty,
                auth_1st_by = string.Empty,
                auth_2nd_by = string.Empty,
                queue_id = _queue_id,
                table_name = _table_name,
                primary_table_column = _column_name,
            };
            queryResults = assignUserBranch(userBranch);

            return queryResults;
        }
        public QueryResult assignUserBranch(cp_branch_info userBranch)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.permission_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.user_id);
                param.Add("pbranch_id", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.branch_id);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.make_dt) ;
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.auth_1st_dt); //Convert.ToDateTime(branchInfo.auth_1st_dt.ToString(), CultureInfo.InvariantCulture)); 
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, userBranch.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.assign_branch_to_user";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = "Branch Permission";
                queryResults.result_guid = userBranch.queue_id;
                userBranch.branch_id = param.Get<string>("presult");

                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(userBranch, queryResults);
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
        public QueryResult grant_menu_to_user(cp_user_grant_menu grantMenu)
        {
            QueryResult queryResults = new QueryResult();
            string _maker_name = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
            if (_maker_name == grantMenu.user_id)
            {
                queryResults.error_msg = "Same user can't set self permission";
                return queryResults;
            }
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pgrant_id", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.grant_id);
                param.Add("pgrant_type", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.grant_type);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.user_id);
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.menu_id);
                param.Add("pactive", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.active);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.make_dt);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.auth_1st_dt); 
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, grantMenu.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.grant_menu_to_user";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = grantMenu.user_id + " Menu Permission";
                queryResults.result_guid = grantMenu.queue_id;
                grantMenu.grant_id = param.Get<string>("presult");
                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(grantMenu, queryResults);
                    queryResults = new QueryResult();
                }
                queryResults.status_code = param.Get<string>("pstatuscode");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult grant_menu_to_role(cp_role_grant_menu role_grant_menu)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pgrant_id", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.grant_id);
                param.Add("pgrant_type", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.grant_type);
                param.Add("prole_id", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.role_id);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.module_id);
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.menu_id);
                param.Add("pactive", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.active);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.make_dt);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, role_grant_menu.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.grant_menu_to_role";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = role_grant_menu.role_id + " Menu Permission";
                queryResults.result_guid = role_grant_menu.queue_id;
                role_grant_menu.grant_id = param.Get<string>("presult");
                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(role_grant_menu, queryResults);
                    queryResults = new QueryResult();
                }
                queryResults.status_code = param.Get<string>("pstatuscode");

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_module_info> get_module_by_user(string User_id)
        {
            List<cp_module_info> moduleInfoList = new List<cp_module_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, User_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_module_by_user";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_module_info modules = new cp_module_info();
                    modules.module_id = result.MODULE_ID;
                    modules.permission_id = result.PERMISSION_ID;
                    modules.module_name = result.MODULE_NAME;
                    modules.module_short_name = result.MODULE_SHORT_NAME;
                    modules.module_ui_ip = result.MODULE_IP;
                    modules.module_nevigation_link = result.MODULE_NEVIGATION_LINK;
                    modules.module_user_id = result.MODULE_USER_ID;
                    modules.module_password = result.MODULE_PASSWORD;
                    modules.module_order = result.MODULE_ORDER;
                    modules.module_image = result.MODULE_IMAGE;
                    modules.module_color_class = result.MODULE_COLOR_CLASS;
                    modules.module_font_awesome = result.MODULE_FONT_AWESOME;
                    modules.module_i_class = result.MODULE_I_CLASS;
                    modules.auth_status_id = result.AUTH_STATUS_ID;
                    modules.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        modules.make_dt = result.MAKE_DT;
                    modules.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.MAKE_DT != null)
                        modules.auth_1st_dt = result.AUTH_1ST_DT;
                    modules.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.MAKE_DT != null)
                        modules.auth_2nd_dt = result.AUTH_2ND_DT;
                    moduleInfoList.Add(modules);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return moduleInfoList;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public List<cp_menu_master> get_menu_by_user(string user_id, string module_id)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, user_id);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, module_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_menu_by_user";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID;
                    menuInfo.menu_title = result.MENU_TITLE;
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.auth_status_id = result.AUTH_STATUS_ID;
                    menuInfo.make_by = result.MAKE_BY;
                    menuInfo.make_dt = result.MAKE_DT;
                    menuInfo.auth_1st_by = result.AUTH_1ST_BY;
                    menuInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    menuInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    menuInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    menuInfoList.Add(menuInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return menuInfoList;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public List<cp_department_info> get_user_department(cp_department_info Department_Info)
        {
            List<cp_department_info> department_info = new List<cp_department_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, Department_Info.permission_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, Department_Info.user_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_user_department";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_department_info departmentInfo = new cp_department_info();
                    departmentInfo.permission_id = result.PERMISSION_ID.ToString();
                    departmentInfo.id = result.ID.ToString();
                    departmentInfo.department_name = result.DEPARTMENT_NAME.ToString();
                    departmentInfo.short_name = result.SHORT_NAME;
                    departmentInfo.auth_status_id = result.AUTH_STATUS_ID;
                    departmentInfo.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        departmentInfo.make_dt = result.MAKE_DT;
                    departmentInfo.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.AUTH_1ST_DT != null)
                        departmentInfo.auth_1st_dt = result.AUTH_1ST_DT;
                    departmentInfo.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.AUTH_2ND_DT != null)
                        departmentInfo.auth_2nd_dt = result.AUTH_2ND_DT;
                    department_info.Add(departmentInfo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return department_info;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public List<cp_employee_designation> get_user_designation(cp_employee_designation Employee_Designation)
        {
            List<cp_employee_designation> DeginfoList = new List<cp_employee_designation>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, Employee_Designation.permission_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, Employee_Designation.user_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_user_designation";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_employee_designation degInfo = new cp_employee_designation();
                    degInfo.permission_id = result.PERMISSION_ID.ToString();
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
        public List<cp_department_info> get_user_department(string user_id)
        {
            cp_department_info cp_Department_Info = new cp_department_info();
            cp_Department_Info.user_id = user_id;
            var result = get_user_department(cp_Department_Info);

            return result;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_employee_designation> get_user_designation(string user_id)
        {
            cp_employee_designation cpEmployeeDesignation= new cp_employee_designation();
            cpEmployeeDesignation.user_id = user_id;
            var result = get_user_designation(cpEmployeeDesignation);

            return result;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public List<cp_branch_info> get_branch_by_user(string _user_name)
        {
            List<cp_branch_info> BranchInfoList = new List<cp_branch_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _user_name);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_user_branch_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_branch_info branchInfo = new cp_branch_info();
                    branchInfo.branch_id = result.BRANCH_ID;
                    branchInfo.permission_id = result.PERMISSION_ID;
                    branchInfo.user_id = result.USER_ID;
                    branchInfo.branch_name = result.BRANCH_NAME;
                    branchInfo.branch_short_name = result.BRANCH_SHORT_NAME;
                    branchInfo.branch_open_date = result.BRANCH_OPEN_DT;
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
        public QueryResult unlock_user(string _user_id)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _user_id);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.unlock_user";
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
        public QueryResult create_user_token(UserDto userDto) 
        {
            QueryResult queryResults = new QueryResult();
            cp_logged_user_token _logged_user_token = new cp_logged_user_token();

            _logged_user_token.user_name = userDto.UserId;
            _logged_user_token.local_ip = _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip;
            _logged_user_token.browser_details = _getLogedInUserInfo.getApiRequestMachcineInfo().browser_details;
            _logged_user_token.jwt_token = userDto.JWT;

            create_logged_user_token(_logged_user_token);
            return queryResults;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public QueryResult create_logged_user_token(cp_logged_user_token _cp_logged_user)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_name", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.user_name);
                param.Add("pbrowser_details", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.browser_details);
                param.Add("plocal_ip", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.local_ip);
                param.Add("pjwt_token", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.jwt_token);
                param.Add("ptoken_request_no", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.token_request_no);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_logged_user_token";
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
        public cp_logged_user_token get_user_token()
        {
            QueryResult queryResults = new QueryResult();
            cp_logged_user_token _logged_user_token = new cp_logged_user_token();
            cp_logged_user_token _logged_user_token2 = new cp_logged_user_token();

            _logged_user_token.user_name = _getLogedInUserInfo.getApiRequestMachcineInfo().user_name;
            _logged_user_token.local_ip = _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip;
            _logged_user_token.browser_details = _getLogedInUserInfo.getApiRequestMachcineInfo().browser_details;

             var  tokenResult = get_logged_user_token(_logged_user_token);
            _logged_user_token2.jwt_token = tokenResult.jwt_token.ToString();
            _logged_user_token2.local_ip = tokenResult.local_ip.ToString();
            _logged_user_token2.user_name = tokenResult.user_name.ToString();
            return _logged_user_token2;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public cp_logged_user_token get_logged_user_token(cp_logged_user_token _cp_logged_user)
        {
            cp_logged_user_token cp_logged_user_token = new cp_logged_user_token();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_name", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.user_name);
                param.Add("pbrowser_details", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.browser_details);
                param.Add("plocal_ip", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.local_ip);
                param.Add("pjwt_token", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.jwt_token);
                param.Add("ptoken_request_no", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.token_request_no);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_logged_user_token";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_logged_user_token.user_name = result.USER_NAME;
                    cp_logged_user_token.browser_details = result.BROWSER_DETAILS;
                    cp_logged_user_token.local_ip = result.LOCAL_IP;
                    cp_logged_user_token.jwt_token = result.JWT_TOKEN;
                    cp_logged_user_token.token_request_no = Convert.ToInt32(result.TOKEN_REQUEST_NO);
                    cp_logged_user_token.last_request_time = Convert.ToString(result.LAST_REQUEST_TIME);
                } 
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return cp_logged_user_token;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public QueryResult delete_user_token()
        {
            QueryResult queryResults = new QueryResult();
            cp_logged_user_token _logged_user_token = new cp_logged_user_token();

            _logged_user_token.user_name = _getLogedInUserInfo.getApiRequestMachcineInfo().user_name;
            _logged_user_token.local_ip = _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip;
            _logged_user_token.browser_details = _getLogedInUserInfo.getApiRequestMachcineInfo().browser_details;

            queryResults = delete_logged_user_token(_logged_user_token);

            return queryResults;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public QueryResult delete_logged_user_token(cp_logged_user_token _cp_logged_user)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_name", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.user_name);
                param.Add("pbrowser_details", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.browser_details);
                param.Add("plocal_ip", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.local_ip);
                param.Add("pjwt_token", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.jwt_token);
                param.Add("ptoken_request_no", OracleDbType.Varchar2, ParameterDirection.Input, _cp_logged_user.token_request_no);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_logged_user_token";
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
