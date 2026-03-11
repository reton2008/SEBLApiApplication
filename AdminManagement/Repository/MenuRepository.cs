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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AdminManagement.Repository
{
    public class MenuRepository : IMenuRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly AppSettings _appSettings;
        QueryResult queryResults = new();

        public MenuRepository(IConfiguration configuration, DatabaseContextReadOnly dbConnection, IOptions<AppSettings> appSettings)
        {
            _configuration = configuration;
            _dbConnection = dbConnection;
            _appSettings = appSettings.Value;
        }

        /********************************************************************************************************************/
        public virtual List<cp_menu_master> getMenuByName(string name)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmenu_title", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_menu_master_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID.ToString();
                    menuInfo.menu_title = result.MENU_TITLE.ToString();
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.module_name = result.MODULE_NAME;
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
        public List<cp_menu_master> getMenuById(string id)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pmenu_title", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_menu_master_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID.ToString();
                    menuInfo.menu_title = result.MENU_TITLE.ToString();
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.module_name = result.MODULE_NAME;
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
        public List<cp_menu_master> getMenuList()
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmenu_title", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_menu_master_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID.ToString();
                    menuInfo.menu_title = result.MENU_TITLE.ToString();
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.module_name = result.MODULE_NAME;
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
        public QueryResult createUpdateMenu(cp_menu_master menuMaster)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.module_id);
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.menu_id);
                param.Add("pmenu_title", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.menu_title);
                param.Add("pparent_menu_id", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.parent_menu_id);
                param.Add("pnavigate_url", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.navigate_url);
                param.Add("pmenu_icon", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.menu_icon);
                param.Add("pmenu_image_url", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.menu_image_url);
                param.Add("pmenu_order", OracleDbType.Int64, ParameterDirection.Input, menuMaster.menu_order);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.make_by);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, menuMaster.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_update_menu_master_info";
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
        public QueryResult deleteMenuById(string id, string make_by)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pmenu_title", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, make_by);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_menu_master_info";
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
        public QueryResult deleteMenuByName(string name, string make_by)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmenu_title", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, make_by);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_menu_master_info";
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
        public virtual List<cp_menu_master> get_user_menu(string userName, string moduleId)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, userName);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, moduleId);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_user_menu";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID.ToString();
                    menuInfo.menu_title = result.MENU_TITLE.ToString();
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.module_name = result.MODULE_NAME;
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
        public virtual List<cp_menu_master> get_menu_list_by_module(string moduleId)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();

            menuInfoList = getMenuList();
            menuInfoList = (List<cp_menu_master>)menuInfoList.Where(x => x.module_id == moduleId.ToString()).ToList(); ;

            return menuInfoList;
        }
        /********************************************************************************************************************/
        
        
        
        /********************************************************************************************************************/
        public virtual List<cp_menu_master> get_menu_list_by_role(string _module_id, string _role_id)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, _module_id);
                param.Add("prole_id", OracleDbType.Varchar2, ParameterDirection.Input, _role_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_menu_list_by_role";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID.ToString();
                    menuInfo.menu_title = result.MENU_TITLE.ToString();
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.module_name = result.MODULE_NAME;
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
        public virtual List<cp_menu_master> get_unassigned_menu_list(string _module_id, string _user_name)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _user_name);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, _module_id);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_unassigned_menu_list";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID.ToString();
                    menuInfo.menu_title = result.MENU_TITLE.ToString();
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.module_name = result.MODULE_NAME;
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
        public virtual List<cp_menu_master> get_unassigned_menu_list_to_role(string _module_id, string _role_id)
        {
            List<cp_menu_master> menuInfoList = new List<cp_menu_master>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("prole_id", OracleDbType.Varchar2, ParameterDirection.Input, _role_id);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, _module_id);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_unassigned_menu_list_to_role";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_menu_master menuInfo = new cp_menu_master();
                    menuInfo.menu_id = result.MENU_ID.ToString();
                    menuInfo.menu_title = result.MENU_TITLE.ToString();
                    menuInfo.parent_menu_id = result.PARENT_MENU_ID;
                    menuInfo.parent_menu_name = result.PARENT_MENU_NAME;
                    menuInfo.navigate_url = result.NAVIGATE_URL;
                    menuInfo.menu_icon = result.MENU_ICON;
                    menuInfo.menu_image_url = result.MENU_IMAGE_URL;
                    menuInfo.menu_order = Convert.ToInt32(result.MENU_ORDER);
                    menuInfo.module_id = result.MODULE_ID;
                    menuInfo.module_name = result.MODULE_NAME;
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
    }
}
