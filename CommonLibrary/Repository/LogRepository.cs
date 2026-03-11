using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Claims;

namespace CommonLibrary.Repository
{
    public class LogRepository : ILogRepository
    {
        cp_api_access_history apiHistory = new cp_api_access_history();

        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IConfiguration _configuration;
        private readonly ILoggerManagerRepository _logger;
        private readonly AppSettings _appSettings;

        public LogRepository(ILoggerManagerRepository logger, IConfiguration configuration, DatabaseContextReadOnly dbConnection, IOptions<AppSettings> appSettings)
        {
            _logger = logger;
            _dbConnection = dbConnection;
            _configuration = configuration;
            _appSettings = appSettings.Value;
        }

        /********************************************************************************************************************/
        public void LogApiItems(HttpContext httpContext, string userName, string err)
        {
            var controllerName = httpContext.GetRouteData().Values["controller"];
            var actionName = httpContext.GetRouteData().Values["action"];
            apiHistory.user_name = httpContext.User.FindFirstValue(ClaimTypes.Name);
            if (apiHistory.user_name is null && httpContext.Request.Path == "/api/Login/login")
            {
                apiHistory.user_name = userName;
            }
            apiHistory.module_id = httpContext.Request.Headers["module_id"].ToString();
            apiHistory.machine_id = httpContext.Connection.Id;
            apiHistory.local_ip = httpContext.Connection.LocalIpAddress.ToString();
            apiHistory.local_port = httpContext.Connection.LocalPort.ToString();
            apiHistory.remote_ip = httpContext.Connection.RemoteIpAddress.ToString();
            apiHistory.remote_port = httpContext.Connection.RemotePort.ToString();
            apiHistory.browser_details = httpContext.Request.Headers["User-Agent"];
            apiHistory.query_string = httpContext.Request.QueryString.ToString();
            apiHistory.path_base = httpContext.Request.PathBase;
            apiHistory.path = httpContext.Request.Path;
            apiHistory.method = httpContext.Request.Method;
            apiHistory.host = httpContext.Request.Host.ToString();
            apiHistory.status_code = httpContext.Response.StatusCode.ToString();
            apiHistory.status_message = (!string.IsNullOrEmpty(err)) ? err : _logger.getHttpStatusMessage(apiHistory.status_code);
            create_api_access_history(apiHistory);

        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult create_api_access_history(cp_api_access_history ApiAccessHistory)
        {
            QueryResult queryResults = new QueryResult();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pid", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.id);
                param.Add("puser_name", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.user_name);
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.module_id);
                param.Add("pmachine_id", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.machine_id);
                param.Add("plocal_ip", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.local_ip);
                param.Add("plocal_port", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.local_port);
                param.Add("premote_ip", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.remote_ip);
                param.Add("premote_port", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.remote_port);
                param.Add("pbrowser_details", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.browser_details);
                param.Add("pquery_string", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.query_string);
                param.Add("ppath_base", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.path_base);
                param.Add("ppath", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.path);
                param.Add("pmethod", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.method);
                param.Add("phost", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.host);
                param.Add("pstatus_code", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.status_code);
                param.Add("pstatus_message", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.status_message);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, ApiAccessHistory.make_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_api_access_history";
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
        public virtual List<cp_api_access_history> get_Api_Access_Histories()
        {
            List<cp_api_access_history> apiAccessHistoryList = new List<cp_api_access_history>();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_name", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_api_access_histor";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_api_access_history apiAccessHistory = new cp_api_access_history();
                    apiAccessHistory.id = result.ID.ToString();
                    apiAccessHistory.user_name = result.USER_NAME;
                    apiAccessHistory.machine_id = result.MACHINE_ID;
                    apiAccessHistory.local_ip = result.LOCAL_IP;
                    apiAccessHistory.local_port = result.LOCAL_PORT;
                    apiAccessHistory.remote_ip = result.REMOTE_IP;
                    apiAccessHistory.remote_port = result.REMOTE_PORT;
                    apiAccessHistory.browser_details = result.BROWSER_DETAILS;
                    apiAccessHistory.query_string = result.QUERY_STRING;
                    apiAccessHistory.path_base = result.PATH_BASE;
                    apiAccessHistory.path = result.PATH;
                    apiAccessHistory.method = result.METHOD;
                    apiAccessHistory.host = result.HOST;
                    apiAccessHistory.status_code = result.STATUS_CODE;
                    apiAccessHistory.status_message = result.STATUS_MESSAGE;
                    apiAccessHistory.make_dt = result.MAKE_DT;

                    apiAccessHistoryList.Add(apiAccessHistory);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return apiAccessHistoryList;
        }

        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public string getLogedinUserName(HttpContext httpContext)
        {
            if (httpContext.Request.Path == "/api/Login/login" || httpContext.Request.Path == "/api/Login/loginWithAd")
            {
                var request = httpContext.Request;
                request.EnableBuffering();
                var stream = request.Body;
                long? length = request.ContentLength;
                if (length != null & length > 0)
                {
                    StreamReader reader = new StreamReader(stream);
                    var jsonstr = reader.ReadToEndAsync().Result;
                    dynamic data = JObject.Parse(jsonstr);
                    apiHistory.user_name = data.userName;
                }

                httpContext.Request.Body.Position = 0;
            }
            return apiHistory.user_name;
        }
        /********************************************************************************************************************/
    }
}
