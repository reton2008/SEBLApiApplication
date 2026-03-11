using AuthorizationManagement.Models;
using AuthorizationManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AuthorizationManagement.Repository
{
    public class AuthorizationRepository : IAuthorizationRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        QueryResult queryResults = new();
        public AuthorizationRepository(IConfiguration configuration,
            DatabaseContextReadOnly dbConnection,
            IOptions<AppSettings> appSettings,
            IGetLogedInUserInfo getLogedInUserInfo)
        {
            _configuration = configuration;
            _dbConnection = dbConnection;
            _appSettings = appSettings.Value;
            _getLogedInUserInfo = getLogedInUserInfo;
        }
        /********************************************************************************************************************/
        public QueryResult CreateAuthorizationLog(object obj, QueryResult queryResult)
        {
            cp_authorization_log List_authorization_Log = new();
            cp_authorization_log updating_List_authorization_Log = new();
            List<cp_authorization_table_attribute> List_authorization_table_attribute = new();
            int _praimary_table_flag = 1;
            var _table_name = obj.GetType().GetProperty("table_name").GetValue(obj, null);

            if (queryResult.status_code == GlobalConstants.c_status_insert.ToString())
            {
                if (queryResult.result_guid != string.Empty)
                {
                    List_authorization_Log.queue_id = Guid.Parse(queryResult.result_guid);
                    _praimary_table_flag = 0;
                }
                List_authorization_Log.module_id = _getLogedInUserInfo.get_request_module_id();
                List_authorization_Log.menu_id = _getLogedInUserInfo.get_request_menu_id();
                List_authorization_Log.table_name = _table_name.ToString();
                List_authorization_Log.table_rowid = queryResult.result_id;
                List_authorization_Log.action_status = "ADD";
                List_authorization_Log.remarks = queryResult.remarks + " Added.";
                List_authorization_Log.primary_table_flag = _praimary_table_flag;
                List_authorization_Log.log_status = GlobalConstants.c_auth_status_unauthorized;
                List_authorization_Log.make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
                create_authorization_log(List_authorization_Log);
                queryResult.result_guid = List_authorization_Log.queue_id.ToString();
            }
            else if (queryResult.status_code == GlobalConstants.c_status_update.ToString())
            {
                var _primary_table_column = obj.GetType().GetProperty("primary_table_column").GetValue(obj, null);
                var _primary_column_value = obj.GetType().GetProperty(_primary_table_column.ToString()).GetValue(obj, null);
                var resultD = get_table_data_by_table_name_column(_table_name.ToString(), _primary_table_column.ToString(), _primary_column_value.ToString());
                List_authorization_table_attribute = GetAttribute(obj);
                foreach (cp_authorization_table_attribute result in List_authorization_table_attribute)
                {
                    foreach (cp_authorization_table_attribute table_result in resultD)
                    {
                        if (result.table_name.ToLower() == table_result.table_name.ToLower() && result.column_name.ToLower() == table_result.column_name.ToLower())
                        {
                            if (result.value != table_result.value)
                            {
                                if (check_attributs_name_to_store(result.column_name) == false)
                                {
                                    updating_List_authorization_Log.module_id = _getLogedInUserInfo.get_request_module_id();
                                    updating_List_authorization_Log.menu_id = _getLogedInUserInfo.get_request_menu_id();
                                    updating_List_authorization_Log.table_name = result.table_name;
                                    updating_List_authorization_Log.table_rowid = queryResult.result_id;
                                    updating_List_authorization_Log.column_name = result.column_name;
                                    updating_List_authorization_Log.data_type = result.data_type;
                                    updating_List_authorization_Log.old_value = table_result.value;
                                    updating_List_authorization_Log.new_value = result.value;
                                    updating_List_authorization_Log.action_status = "EDT";
                                    updating_List_authorization_Log.remarks = queryResult.remarks + " Edited.";
                                    updating_List_authorization_Log.primary_table_flag = _praimary_table_flag;
                                    updating_List_authorization_Log.log_status = GlobalConstants.c_auth_status_unauthorized;
                                    updating_List_authorization_Log.make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
                                    create_authorization_log(updating_List_authorization_Log);
                                    _praimary_table_flag = 0;
                                }
                            }
                        }
                    }
                }
                queryResult.result_guid = updating_List_authorization_Log.queue_id.ToString();
            }
            else if (queryResult.status_code == GlobalConstants.c_status_delete.ToString()) 
            {
                if (queryResult.result_guid != string.Empty)
                {
                    List_authorization_Log.queue_id = Guid.Parse(queryResult.result_guid);
                    _praimary_table_flag = 0;
                }
                List_authorization_Log.module_id = _getLogedInUserInfo.get_request_module_id();
                List_authorization_Log.menu_id = _getLogedInUserInfo.get_request_menu_id();
                List_authorization_Log.table_name = _table_name.ToString();
                List_authorization_Log.table_rowid = queryResult.result_id;
                List_authorization_Log.action_status = "DEL";
                List_authorization_Log.remarks = queryResult.remarks + " Deleted.";
                List_authorization_Log.primary_table_flag = _praimary_table_flag;
                List_authorization_Log.log_status = GlobalConstants.c_auth_status_unauthorized;
                List_authorization_Log.make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
                create_authorization_log(List_authorization_Log);
                queryResult.result_guid = List_authorization_Log.queue_id.ToString();
            }
            return queryResults;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public QueryResult CreateAuthorizationLog(string _module_id, Guid _queue_id, string _menu_id, string _table_name, string _table_rowid,
            string _column_name, string _data_type, string _old_value, string _new_value, string _remarks, string _action_status,
            int _primary_table_flag, string _log_status, string _reason_decline, QueryResult queryResult)
        {
            cp_authorization_log List_authorization_Log = new();
            cp_authorization_log updating_List_authorization_Log = new();
            List<cp_authorization_table_attribute> List_authorization_table_attribute = new();

            if (_queue_id != Guid.Empty)
                List_authorization_Log.queue_id = _queue_id;
            List_authorization_Log.module_id = _getLogedInUserInfo.get_request_module_id();
            List_authorization_Log.menu_id = _getLogedInUserInfo.get_request_module_id();
            List_authorization_Log.table_name = _table_name.ToString();
            List_authorization_Log.table_rowid = queryResult.result_id;
            List_authorization_Log.action_status = "ADD";
            List_authorization_Log.remarks = queryResult.result_guid + " Added.";
            List_authorization_Log.primary_table_flag = 1;
            List_authorization_Log.log_status = GlobalConstants.c_auth_status_unauthorized;
            List_authorization_Log.make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
            create_authorization_log(List_authorization_Log);

            queryResults.result_guid = List_authorization_Log.queue_id.ToString();
            return queryResults;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public bool check_attributs_name_to_store(string _column_name)
        {
            if (_column_name.ToString().ToUpper() == "AUTH_STATUS_ID" || _column_name.ToString().ToUpper() == "AUTH STATUS ID")
                return true;
            if (_column_name.ToString().ToUpper() == "AUTH_1ST_BY" || _column_name.ToString().ToUpper() == "AUTH 1ST BY")
                return true;
            if (_column_name.ToString().ToUpper() == "AUTH_1ST_DT" || _column_name.ToString().ToUpper() == "AUTH 1ST DT")
                return true;
            if (_column_name.ToString().ToUpper() == "AUTH_2ND_BY" || _column_name.ToString().ToUpper() == "AUTH 2ND BY")
                return true;
            if (_column_name.ToString().ToUpper() == "AUTH_2ND_DT" || _column_name.ToString().ToUpper() == "AUTH 2ND DT")
                return true;
            if (_column_name.ToString().ToUpper() == "MAKE_DT" || _column_name.ToString().ToUpper() == "MAKE DT")
                return true;
            if (_column_name.ToString().ToUpper() == "MAKE_BY" || _column_name.ToString().ToUpper() == "MAKE BY")
                return true;
            if (_column_name.ToString().ToUpper() == "ID" || _column_name.ToString().ToUpper() == "Id")
                return true;
            if (_column_name.ToString().ToUpper() == "USER_ID" || _column_name.ToString().ToUpper() == "USER ID")
                return true;
            if (_column_name.ToString().ToUpper() == "GRANT_ID" || _column_name.ToString().ToUpper() == "GRANT ID")
                return true;
            if (_column_name.ToString().ToUpper() == "NORMALIZEDUSERNAME")
                return true;
            if (_column_name.ToString().ToUpper() == "SECURITYSTAMP")
                return true;
            if (_column_name.ToString().ToUpper() == "PASSWORDHASH")
                return true;
            if (_column_name.ToString().ToUpper() == "CONCURRENCYSTAMP")
                return true;

            return false;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public static List<cp_authorization_table_attribute> GetAttribute(object obj)
        {
            List<cp_authorization_table_attribute> list_attributes = new();
            var _table_name = obj.GetType().GetProperty("table_name").GetValue(obj, null);
            Type t = obj.GetType();
            PropertyInfo[] propertiesInfo = t.GetProperties();
            foreach (PropertyInfo propertyInfo in propertiesInfo)
            {
                cp_authorization_table_attribute attribute = new();

                if (!string.IsNullOrEmpty(propertyInfo.Name))
                {
                    attribute.column_name = propertyInfo.Name;                    
                }
                if (!string.IsNullOrEmpty(propertyInfo.PropertyType.Name)) 
                {
                    attribute.data_type = propertyInfo.PropertyType.Name;
                }
                if (propertyInfo.GetValue(obj, null) !=null)
                {
                    object property_value = propertyInfo.GetValue(obj, null);
                    if (property_value != null) 
                    {
                        attribute.value = property_value.ToString();
                    }                    
                }
                if (!string.IsNullOrEmpty(_table_name.ToString()))
                {
                    attribute.table_name = _table_name.ToString();
                }
                list_attributes.Add(attribute);

            }
            list_attributes = list_attributes.Where(x => x.value != string.Empty).ToList();
            return list_attributes;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public QueryResult create_authorization_log(cp_authorization_log authorization_log)
        {
            QueryResult queryResults = new QueryResult();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.module_id);
                param.Add("pqueue_id", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.queue_id);
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.menu_id);
                param.Add("ptable_name", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.table_name);
                param.Add("ptable_rowid", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.table_rowid);
                param.Add("pcolumn_name", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.column_name);
                param.Add("pdata_type", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.data_type);
                param.Add("pold_value", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.old_value);
                param.Add("pnew_value", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.new_value);
                param.Add("paction_status", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.action_status);
                param.Add("premarks", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.remarks);
                param.Add("pprimary_table_flag", OracleDbType.Int64, ParameterDirection.Input, authorization_log.primary_table_flag);
                param.Add("plog_status", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.log_status);
                param.Add("preason_decline", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.reason_decline);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.make_by);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, authorization_log.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_authorization_log";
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
        public QueryResult get_rowid_by_table_name_column(string _table_name, string _column_name, string _column_value)
        {
            string deparmemnt_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_table_name", OracleDbType.Varchar2, ParameterDirection.Input, _table_name);
                param.Add("p_column_name", OracleDbType.Varchar2, ParameterDirection.Input, _column_name);
                param.Add("p_value", OracleDbType.Varchar2, ParameterDirection.Input, _column_value);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.get_rowid_by_table_name_column";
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
        public QueryResult get_rowid_by_table_name_multi_column(string _table_name, string _column_name1, string _column_value1, string _column_name2, string _column_value2)
        {
            string deparmemnt_id = string.Empty;
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_table_name", OracleDbType.Varchar2, ParameterDirection.Input, _table_name);
                param.Add("p_column_name1", OracleDbType.Varchar2, ParameterDirection.Input, _column_name1);
                param.Add("p_value1", OracleDbType.Varchar2, ParameterDirection.Input, _column_value1);
                param.Add("p_column_name2", OracleDbType.Varchar2, ParameterDirection.Input, _column_name2);
                param.Add("p_value2", OracleDbType.Varchar2, ParameterDirection.Input, _column_value2);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.get_rowid_by_table_name_multi_column";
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
        public List<cp_authorization_table_attribute>  get_table_data_by_table_name_column(string _table_name, 
            string _column_name, string _column_value)
        {
            List<cp_authorization_table_attribute> list_attributes = new();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_table_name", OracleDbType.Varchar2, ParameterDirection.Input, _table_name);
                param.Add("p_column_name", OracleDbType.Varchar2, ParameterDirection.Input, _column_name);
                param.Add("p_value", OracleDbType.Varchar2, ParameterDirection.Input, _column_value);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_table_data_by_table_name_column";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                if (Resultset.Count > 0) 
                {
                    foreach (var item in (IDictionary<string, object>)Resultset.FirstOrDefault())
                    {                     
                        cp_authorization_table_attribute attribute = new();
                        attribute.table_name = _table_name;
                        attribute.column_name = item.Key;
                        if (item.Value == null) 
                            attribute.value = string.Empty;
                        else
                            attribute.value = item.Value.ToString();
                        list_attributes.Add(attribute);
                    }

                }                
            }
            catch (Exception ex)
            {
                var param = new OracleDynamicParameters();
                param.Add("p_table_name", OracleDbType.Varchar2, ParameterDirection.Input, "cp_authorization_log");
                param.Add("p_column_name", OracleDbType.Varchar2, ParameterDirection.Input, _column_name);
                param.Add("p_value", OracleDbType.Varchar2, ParameterDirection.Input, _column_value);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_table_data_by_table_name_column";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                if (Resultset != null)
                {
                    foreach (var item in (IDictionary<string, object>)Resultset.FirstOrDefault())
                    {
                        cp_authorization_table_attribute attribute = new();
                        attribute.table_name = _table_name;
                        attribute.column_name = item.Key;
                        if (item.Value == null)
                            attribute.value = string.Empty;
                        else
                            attribute.value = item.Value.ToString();
                        list_attributes.Add(attribute);
                    }

                }
                if (list_attributes.Count() > 0)
                    throw ex;
            }

            return list_attributes;
        }
        /********************************************************************************************************************/
        
        
        
        
        /********************************************************************************************************************/
        public string get_single_column_by_table_name_column(string _table_name, string _column_name, string _column_value, string _returned_column_name)
        {
            string result = string.Empty;
            try
            {
                var list_attributes_result = get_table_data_by_table_name_column(_table_name, _column_name, _column_value);
                foreach (var item in list_attributes_result)
                {
                    if(item.column_name == _returned_column_name)
                        result = item.value;
                }
            }
            catch (Exception ex)
            {
                 throw ex;
            }

            return result;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public List<cp_authorization_log> get_unauthorize_data_by_queue_id(string _queue_id)
        {
            List<cp_authorization_log> log_data_list = new();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_queue_id", OracleDbType.Varchar2, ParameterDirection.Input, _queue_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_unauthorize_data_by_queue_id";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
                if (Resultset != null)
                {
                    foreach (var item in Resultset)
                    {
                        cp_authorization_log log_data = new();
                        log_data.module_id= item.MODULE_ID;
                        log_data.queue_id= Guid.Parse(item.QUEUE_ID);
                        log_data.menu_id= item.MENU_ID;
                        log_data.table_name= item.TABLE_NAME;
                        log_data.table_rowid= item.TABLE_ROWID;
                        log_data.column_name= item.COLUMN_NAME;
                        log_data.data_type= item.DATA_TYPE;
                        log_data.old_value= item.OLD_VALUE;
                        log_data.new_value= item.NEW_VALUE;
                        log_data.action_status= item.ACTION_STATUS;
                        log_data.remarks= item.REMARKS;
                        log_data.make_by= item.MAKE_BY;
                        log_data.make_dt= item.MAKE_DT.ToString("MMMM dd, yyyy H:mm");
                        log_data.auth_1st_by= item.AUTH_1ST_BY;
                        log_data.auth_2nd_by= item.AUTH_2ND_BY;
                        log_data.auth_1st_dt= item.AUTH_1ST_DT;
                        log_data.auth_2nd_dt= item.AUTH_2ND_DT;
                        log_data.primary_table_flag= item.PRIMARY_TABLE_FLAG;
                        log_data.log_status= item.LOG_STATUS;
                        log_data.reason_decline = item.REASON_DECLINE;
                        log_data_list.Add(log_data);
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return log_data_list;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<object> get_unauthorized_menu_list(string _module_id, string _user_id)
        {
            List<object> menuInfoList = new List<object>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _user_id);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, _module_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.user_access_in_application";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_authorization_table_attribute menuInfo = new cp_authorization_table_attribute();
                    menuInfo.column_name = result.MENU_ID;
                    menuInfo.value = result.MENU_TITLE;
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
        public List<object> get_unauthorized_data_list(string _module_id, string _menu_id)
        {
            List<object> _result_list = new List<object>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmenu_id", OracleDbType.Varchar2, ParameterDirection.Input, _menu_id);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, _module_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_unauthorized_data_list";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_authorization_log _auth_data = new cp_authorization_log();
                    _auth_data.module_id = result.MODULE_ID;
                    _auth_data.menu_id = result.MENU_ID;
                    _auth_data.queue_id = Guid.Parse(result.QUEUE_ID);
                    _auth_data.action_status = result.ACTION_STATUS;
                    _auth_data.remarks = result.REMARKS;
                    _auth_data.make_by = result.MAKE_BY;
                    _auth_data.make_dt = result.MAKE_DT.ToString("MMMM dd, yyyy H:mm");
                    _result_list.Add(_auth_data);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _result_list;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public object get_unauthorized_data(string _queue_id)
        {
            List<cp_authorization_table_attribute> _attributes_list = new();
            List<cp_authorization_table_attribute> _attributes_list2 = new();
            List<cp_authorization_log> _auth_data = new List<cp_authorization_log>();
            string _table_name = string.Empty;
            _auth_data = get_unauthorize_data_by_queue_id(_queue_id);
            if (_auth_data.Count > 0)
            {
                foreach (cp_authorization_log result in _auth_data) 
                {
                    List<cp_authorization_table_attribute> list_attributes = new();
                    cp_authorization_table_attribute _attributes = new();

                    if (result.action_status == "ADD")
                    {
                        if (_table_name != result.table_name)
                        {
                            var list_attributes_result = get_table_data_by_table_name_column(result.table_name, "ROWID", result.table_rowid);
                            foreach (var item in list_attributes_result)
                            {
                                cp_authorization_table_attribute attribute = new();
                                attribute.table_name = string.Empty;
                                attribute.column_name = item.column_name.Replace("_", " "); 
                                if (item.value == null)
                                    attribute.value = string.Empty;
                                else
                                    attribute.value = item.value.ToString();
                                list_attributes.Add(attribute);
                            }
                        }
                    }
                    if (result.action_status == "EDT") 
                    {
                        if (!string.IsNullOrEmpty(result.new_value)) 
                        {
                            _attributes.column_name = result.column_name.Replace("_"," ");
                            _attributes.table_name = result.column_name;
                            _attributes.value = result.new_value;
                            _attributes.old_value = result.old_value;
                            list_attributes.Add(_attributes);
                        }
                    }
                    if (result.action_status == "DEL") 
                    {
                        if (_table_name != result.table_name)
                        {
                            list_attributes = get_table_data_by_table_name_column(result.table_name, "ROWID", result.table_rowid);
                        }
                    }
                    if (list_attributes != null) 
                    {
                        _attributes_list.AddRange(list_attributes);
                    }
                    _table_name = result.table_name;
                }                
            }
            foreach (cp_authorization_table_attribute result in _attributes_list)
            {
                cp_authorization_table_attribute attribute = new();
                if (check_attributs_name_to_store(result.column_name) == false) 
                {
                    attribute.table_name = result.table_name;
                    attribute.column_name = result.column_name;
                    attribute.data_type = result.data_type;
                    attribute.value = result.value;
                    attribute.old_value = result.old_value;
                    _attributes_list2.Add(attribute);
                }                
            }
            if (_attributes_list2 == null)
                return _attributes_list;
            return _attributes_list2;
        }

        /********************************************************************************************************************/
        


        /********************************************************************************************************************/
        public QueryResult authorization_decline_by_queue_id(cp_authorization_log _athorization_log)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pqueue_id", OracleDbType.Varchar2, ParameterDirection.Input, _athorization_log.queue_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("plog_status", OracleDbType.Varchar2, ParameterDirection.Input, _athorization_log.log_status);
                param.Add("pdecline_reason", OracleDbType.Varchar2, ParameterDirection.Input, _athorization_log.reason_decline);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.authorization_decline_by_queue_id";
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
