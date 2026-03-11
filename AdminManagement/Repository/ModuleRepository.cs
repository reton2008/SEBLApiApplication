using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using AuthorizationManagement.Repository;
using AuthorizationManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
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
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AdminManagement.Repository
{
    public class ModuleRepository : IModuleRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IConfiguration _configuration;
        private readonly AppSettings _appSettings;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        private readonly IAuthorizationRepository _authorizationRepository;
        QueryResult queryResults = new();
        public ModuleRepository(IConfiguration configuration, 
            DatabaseContextReadOnly dbConnection, 
            IOptions<AppSettings> appSettings,
            IGetLogedInUserInfo getLogedInUserInfo,
            IAuthorizationRepository authorizationRepository)
        {            
            _configuration = configuration;
            _dbConnection = dbConnection;
            _getLogedInUserInfo = getLogedInUserInfo;
            _appSettings = appSettings.Value;
            _authorizationRepository = authorizationRepository;

        }
        /********************************************************************************************************************/
        public virtual List<cp_module_info> getModuleByName(string name)
        {
            List<cp_module_info> moduleInfoList = new List<cp_module_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmodule_name", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output); 
                string query = _appSettings.DbPrefix + "CP_Admin.get_module_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_module_info modules = new cp_module_info();
                    modules.module_id = result.MODULE_ID.ToString();
                    modules.module_name = result.MODULE_NAME.ToString();
                    modules.module_short_name = result.MODULE_SHORT_NAME;
                    modules.module_ui_ip = result.MODULE_UI_IP;
                    modules.module_api_ip = result.MODULE_API_IP;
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
        public List<cp_module_info> getModuleByID(string id)
        {
            List<cp_module_info> moduleInfoList = new List<cp_module_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pmodule_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_module_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_module_info modules = new cp_module_info();
                    modules.module_id = result.MODULE_ID.ToString();
                    modules.module_name = result.MODULE_NAME.ToString();
                    modules.module_short_name = result.MODULE_SHORT_NAME;
                    modules.module_ui_ip = result.MODULE_UI_IP;
                    modules.module_api_ip = result.MODULE_API_IP;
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
        public List<cp_module_info> getModuleList()
        {
            List<cp_module_info> moduleInfoList = new List<cp_module_info>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmodule_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_module_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_module_info modules = new cp_module_info();
                    modules.module_id = result.MODULE_ID.ToString();
                    modules.module_name = result.MODULE_NAME.ToString();
                    modules.module_short_name = result.MODULE_SHORT_NAME;
                    modules.module_ui_ip = result.MODULE_UI_IP;
                    modules.module_api_ip = result.MODULE_API_IP;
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
        public QueryResult createUpdateModule(cp_module_info moduleInfo)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_id);
                param.Add("pmodule_name", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_name);
                param.Add("pmodule_short_name", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_short_name);
                param.Add("pmodule_ui_ip", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_ui_ip);
                param.Add("pmodule_api_ip", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_api_ip);
                param.Add("pmodule_nevigation_link", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_nevigation_link);
                param.Add("pmodule_user_id", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_user_id);
                param.Add("pmodule_password", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_password);
                param.Add("pmodule_order", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_order);
                param.Add("pmodule_image", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_image);
                param.Add("pmodule_color_class", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_color_class);
                param.Add("pmodule_font_awesome", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_font_awesome);
                param.Add("pmodule_i_class", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.module_i_class);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.make_dt);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, moduleInfo.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_update_module_info";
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
        public QueryResult deleteModuleById(string id, string make_by)
        {
            cp_module_info moduleInfo = new cp_module_info();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, id);
                param.Add("pmodule_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_module_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = "Module Permission";
                queryResults.result_guid = moduleInfo.queue_id;
                moduleInfo.module_id = param.Get<string>("presult");

                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(moduleInfo, queryResults);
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
        public QueryResult deleteModuleByName(string name, string make_by)
        {
            cp_module_info moduleInfo = new cp_module_info();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pmodule_name", OracleDbType.Varchar2, ParameterDirection.Input, name);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.delete_module_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
                queryResults.remarks = "Module Permission Deleted";
                queryResults.result_guid = moduleInfo.queue_id;
                moduleInfo.module_id = param.Get<string>("presult");

                if (!string.IsNullOrEmpty(queryResults.result_id))
                {
                    _authorizationRepository.CreateAuthorizationLog(moduleInfo, queryResults);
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
        public QueryResult createUpdateModuleDocumentConfig(cp_document_upload_config cp_Document_Upload)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.module_id);
                param.Add("pftp_location", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.ftp_location);
                param.Add("pftp_folder_nm", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.ftp_folder_nm);
                param.Add("psave_filepath", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.save_filepath);
                param.Add("pftp_user_nm", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.ftp_user_nm);
                param.Add("pftp_password", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.ftp_password);
                param.Add("pencrypt_flag", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.encrypt_flag);
                param.Add("plocal_decrypt_filepath", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.local_decrypt_filepath);
                param.Add("plocal_filepath", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.local_filepath);
                param.Add("pftp_flag", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.ftp_flag);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, cp_Document_Upload.auth_2nd_dt);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_update_upload_document_config";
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
        public List<cp_document_upload_config> getDocumentUploadConfigureList(string module_id)
        {
            List<cp_document_upload_config> moduleInfoList = new ();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, module_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_document_upload_configuration";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_document_upload_config configureList = new cp_document_upload_config();
                    configureList.module_id = result.MODULE_ID;
                    configureList.ftp_location = result.FTP_LOCATION;
                    configureList.ftp_folder_nm = result.FTP_FOLDER_NM;
                    configureList.save_filepath = result.SAVE_FILEPATH;
                    configureList.ftp_user_nm = result.FTP_USER_NM;
                    configureList.ftp_password = result.FTP_PASSWORD;
                    configureList.encrypt_flag = result.ENCRYPT_FLAG;
                    configureList.local_decrypt_filepath = result.LOCAL_DECRYPT_FILEPATH;
                    configureList.local_filepath = result.LOCAL_FILEPATH;
                    configureList.ftp_flag = result.FTP_FLAG;
                    configureList.auth_status_id = result.AUTH_STATUS_ID;
                    configureList.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        configureList.make_dt = result.MAKE_DT;
                    configureList.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.MAKE_DT != null)
                        configureList.auth_1st_dt = result.AUTH_1ST_DT;
                    configureList.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.MAKE_DT != null)
                        configureList.auth_2nd_dt = result.AUTH_2ND_DT;
                    moduleInfoList.Add(configureList);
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
        public QueryResult create_update_application_roles(cp_application_roles cp_Application_Roles)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("prole_id", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.role_id);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.module_id);
                param.Add("prole_name", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.role_name);
                param.Add("papi_access_role", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.api_access_role);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, cp_Application_Roles.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_application_roles";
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
        public List<cp_application_roles> get_application_roles_list(string _module_id, string _user_id)
        {
            List<cp_application_roles> cp_application_roles_list = new();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, _module_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _user_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_application_roles_list";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_application_roles _application_roles = new cp_application_roles();
                    _application_roles.module_id = result.MODULE_ID;
                    _application_roles.module_name = result.MODULE_NAME;
                    _application_roles.role_id = result.ROLE_ID;
                    _application_roles.role_name = result.ROLE_NAME;
                    _application_roles.api_access_role = result.API_ACCESS_ROLE;
                    _application_roles.auth_status_id = result.AUTH_STATUS_ID;
                    _application_roles.make_by = result.MAKE_BY;
                    if (result.MAKE_DT != null)
                        _application_roles.make_dt = result.MAKE_DT;
                    _application_roles.auth_1st_by = result.AUTH_1ST_BY;
                    if (result.MAKE_DT != null)
                        _application_roles.auth_1st_dt = result.AUTH_1ST_DT;
                    _application_roles.auth_2nd_by = result.AUTH_2ND_BY;
                    if (result.MAKE_DT != null)
                        _application_roles.auth_2nd_dt = result.AUTH_2ND_DT;
                    cp_application_roles_list.Add(_application_roles);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return cp_application_roles_list;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public List<cp_application_roles> get_application_roles_by_id(string _role_id)
        {
            var _role_list = get_application_roles_list(string.Empty, string.Empty);
            var result = _role_list.Where(roles => roles.role_id == _role_id).ToList();
            return result;
        }
        /********************************************************************************************************************/
    }
}
