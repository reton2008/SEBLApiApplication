using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using AuthorizationManagement.Models;
using AuthorizationManagement.Repository;
using AuthorizationManagement.Repository.IRepository;
using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using cPointWebService.Services;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using LogInManagement.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using UserManagement.Models;
using UserManagement.Repository.IRepository;

namespace cPointWebService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorizationController : ControllerBase
    {
        //******************************************************************************************
        ///     Controller File : AuthorizationController
        ///		Author          : Atikur Rahaman
        ///		Purpose         : Used for Authorization Related Controlling
        ///		Creation        : 07/02/2024
        ///		====================================================================================
        ///		Modification History
        ///		Author	 Date        Description of change
        ///		
        //******************************************************************************************


        private readonly IAuthorizationRepository _authorizationRepository;
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly AppSettings _appSettings;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        QueryResult queryResults = new();

        public AuthorizationController(IAuthorizationRepository authorizationRepository,
            IGetLogedInUserInfo getLogedInUserInfo,
            DatabaseContextReadOnly dbConnection, 
            IOptions<AppSettings> appSettings)
        {
            _authorizationRepository = authorizationRepository;
            _dbConnection = dbConnection;
            _appSettings = appSettings.Value;
            _getLogedInUserInfo = getLogedInUserInfo;
        }


        /*******************************************************************************************************************/
        [HttpGet("get_unauthorized_menu_list")]
        [Authorize(Policy = "UserAccess")]
        public object get_unauthorized_menu_list(string _module_id, string _user_id)
        {
            string _request_module_id = _getLogedInUserInfo.get_request_module_id();
            if(!string.IsNullOrEmpty(_request_module_id))
               _module_id = _request_module_id;
            _user_id = _getLogedInUserInfo.getLogedInUserInfo()._user_name ?? _user_id;
            var result = _authorizationRepository.get_unauthorized_menu_list(_module_id, _user_id);
            return result;
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_unauthorized_data_list")]
        [Authorize(Policy = "UserAccess")]
        public object get_unauthorized_data_list(string _module_id, string _menu_id)
        {
            string _request_module_id = string.Empty;
            if (string.IsNullOrEmpty(_module_id))
                _request_module_id = _getLogedInUserInfo.get_request_module_id();
            else
                _request_module_id = _module_id;
            var result = _authorizationRepository.get_unauthorized_data_list(_request_module_id, _menu_id);
            return result;
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_unauthorized_data")]
        [Authorize(Policy = "UserAccess")]
        public object get_unauthorized_data(string _queue_id)
        {
            var result = _authorizationRepository.get_unauthorized_data(_queue_id);
            return result;
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("authorization_decline_by_queue_id")]
        [Authorize(Policy = "UserAccess")]
        public QueryResult authorization_decline_by_queue_id(cp_authorization_log _authorization_log)
        {
            queryResults = _authorizationRepository.authorization_decline_by_queue_id(_authorization_log);
            return queryResults;
        }
        /*******************************************************************************************************************/

    }
}
