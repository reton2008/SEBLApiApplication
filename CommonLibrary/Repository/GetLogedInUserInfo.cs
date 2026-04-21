using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Models;

namespace CommonLibrary.Repository
{
    public class GetLogedInUserInfo : IGetLogedInUserInfo
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        LogedInUserInfo _user_info = new ();
        cp_logged_user_token logged_user_token = new();

        public GetLogedInUserInfo(IHttpContextAccessor httpContextAccessor) 
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /********************************************************************************************************************/
        public LogedInUserInfo getLogedInUserInfo()
        {
            _user_info._user_id = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            _user_info._user_name = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
            _user_info._email = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email);
            _user_info._role = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
            _user_info._first_name = _httpContextAccessor.HttpContext?.User.FindFirstValue("firstname");
            _user_info._last_name = _httpContextAccessor.HttpContext?.User.FindFirstValue("lastname");
            _user_info._cbs_user_id = _httpContextAccessor.HttpContext?.User.FindFirstValue("cbs_user_id");
            _user_info._branch_id = _httpContextAccessor.HttpContext?.User.FindFirstValue("BranchId");
            _user_info._dept_id = _httpContextAccessor.HttpContext?.User.FindFirstValue("DeptId");
            return _user_info;
        }
        /********************************************************************************************************************/





        /********************************************************************************************************************/
        public string get_request_menu_id()
        {
            var requested_menu_id = _httpContextAccessor.HttpContext.Request.Headers["menu_id"];
            if(string.IsNullOrEmpty(requested_menu_id))
                return string.Empty;
            return requested_menu_id;
        }
        /********************************************************************************************************************/





        /********************************************************************************************************************/
        public string get_request_module_id()
        {
            var requested_module_id = _httpContextAccessor.HttpContext.Request.Headers["module_id"];
            if (string.IsNullOrEmpty(requested_module_id))
                return string.Empty;
            if (requested_module_id == "{}" || string.IsNullOrEmpty(requested_module_id))
                requested_module_id = string.Empty;
            return requested_module_id;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        public cp_logged_user_token getApiRequestMachcineInfo()
        {
            logged_user_token.user_name = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
            logged_user_token.branch_id = _httpContextAccessor.HttpContext?.User.FindFirstValue("BranchId");
            logged_user_token.dept_id = _httpContextAccessor.HttpContext?.User.FindFirstValue("DeptId");
            logged_user_token.designation_id = _httpContextAccessor.HttpContext?.User.FindFirstValue("designationId");
            //logged_user_token.local_ip = _httpContextAccessor.HttpContext?.Connection.LocalIpAddress.ToString();
            logged_user_token.local_ip = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress.ToString();
            logged_user_token.browser_details = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"];

            return logged_user_token;
        }
        /********************************************************************************************************************/
    }
}
