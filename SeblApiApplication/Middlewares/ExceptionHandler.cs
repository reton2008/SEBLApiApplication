using CommonLibrary.Models;
using CommonLibrary.Repository;
using CommonLibrary.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Claims;
using UserManagement.Repository.IRepository;
using cPointWebService.Middlewares;
using AdminManagement.Repository.IRepository;
using AdminManagement.Repository;
using AdminManagement.Models;

namespace cPointWebService.Middlewares
{
    public class ExceptionHandler
    {
        cp_api_access_history apiHistory = new cp_api_access_history();
        List<cp_module_info> cpModuleinfo = new();
        private readonly RequestDelegate _next;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        private readonly ILoggerManagerRepository _logger;
        private readonly ILogRepository _logRepository;
        private readonly IApiSecurityRepository _apiSecurity;
        private readonly IModuleRepository _moduleRepository;
        string errMessage = string.Empty;

        public ExceptionHandler(RequestDelegate next, ILoggerManagerRepository logger, ILogRepository logRepository, IApiSecurityRepository apiSecurity,IModuleRepository moduleRepository, IGetLogedInUserInfo getLogedInUserInfo)
        {
            _logger = logger;
            _next = next;
            _logRepository = logRepository;
            _apiSecurity = apiSecurity;
            _moduleRepository = moduleRepository;
            _getLogedInUserInfo = getLogedInUserInfo;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            var beforeendpoint = httpContext.GetEndpoint();

            string userName = _logRepository.getLogedinUserName(httpContext);
            if (string.IsNullOrEmpty(userName)) 
            {
                userName = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
                //string _module_id = httpContext.Request.Headers["module_id"].ToString();
                //if (string.IsNullOrEmpty(_module_id))
                //{
                //    errMessage = "Module Not Found In Header!.";
                //    await UserDafaultException(httpContext, errMessage);
                //    return;
                //}
            } 

            try
            {
                await _next(httpContext);                
            }
            catch (Exception ex)
            {
               errMessage = ex.Message;
               await HandleExceptionAsync(httpContext, ex);
            }
            _logRepository.LogApiItems(httpContext, userName, errMessage);
            var afterendpoint = httpContext.GetEndpoint();
        }

        private Task<Task> HandleExceptionAsync(HttpContext httpContext, Exception ex)
        {
            QueryResult objResponse = new QueryResult();
            objResponse.status_code = httpContext.Response.StatusCode.ToString();
            objResponse.error_msg = (ex.InnerException != null) ? ex.GetBaseException().Message : ex.Message;
            _logger.LogError(ex);
            string res = JsonConvert.SerializeObject(objResponse);
            httpContext.Response.StatusCode = (int)HttpStatusCode.OK;
            httpContext.Response.ContentType = "application/json";
            return Task.FromResult(httpContext.Response.WriteAsync(res.ToString()));
        }

        private Task<Task> UserDafaultException(HttpContext httpContext, string ermessage)
        {
            QueryResult objResponse = new QueryResult();
            objResponse.status_code = httpContext.Response.StatusCode.ToString();
            objResponse.error_msg = ermessage;
            _logger.LogError(ermessage);
            string res = JsonConvert.SerializeObject(objResponse);
            httpContext.Response.StatusCode = (int)HttpStatusCode.OK;
            httpContext.Response.ContentType = "application/json";
            return Task.FromResult(httpContext.Response.WriteAsync(res.ToString()));
        }

    }
}
