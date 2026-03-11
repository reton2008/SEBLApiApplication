using AdminManagement.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using CommonLibrary.Models;
using UserManagement.Repository.IRepository;
using AdminManagement.Models;
using CommonLibrary.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using System.Reflection;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserPermissionController : Controller
    {
        private readonly IUsersRepository _usersRepository;
        private readonly ILogRepository _logRepository;
        QueryResult queryResult = new();

        public UserPermissionController(IUsersRepository usersRepository, ILogRepository logRepository)
        {
            _usersRepository = usersRepository;
            _logRepository = logRepository;
        }


        /*******************************************************************************************************************/
        [HttpPost("assign_department_to_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult assignDepartmentToUser(cp_department_info departmentInfo)
        {
            queryResult = _usersRepository.assignUserDepartment(departmentInfo.permission_id, departmentInfo.user_id, departmentInfo.id, departmentInfo.make_by, "cp_user_department", "ID", string.Empty);
            if(queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("assign_designation_to_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult assignDesignationToUser(cp_employee_designation designationInfo)
        {
            queryResult = _usersRepository.assignUserDesignation(designationInfo.permission_id,designationInfo.user_id, designationInfo.id, designationInfo.make_by, "cp_user_designation", "ID", string.Empty);
            if (queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("assign_module_to_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult assignModuleToUser(cp_module_info moduleInfo)
        {
            queryResult = _usersRepository.assignUserModule(moduleInfo);
            if (queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/



        
        /*******************************************************************************************************************/
        [HttpPost("remove_module_from_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult removeModuleFromUser(string id,string _user_id, string _module_id, string _role_id)
        {
            queryResult = _usersRepository.removeUserModule(id, _user_id, _module_id, _role_id, string.Empty, string.Empty, string.Empty, string.Empty);
            if (queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("update_module_role_for_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult update_module_role_for_user(string id, string _user_id, string _module_id, string _role_id)
        {
            queryResult = _usersRepository.assignUserModule(id, _user_id, _module_id, _role_id, string.Empty, string.Empty, string.Empty, string.Empty);
            if (queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("assign_branch_to_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult assignBranchToUser(cp_branch_info branchInfo)
        {
            queryResult = _usersRepository.assignUserBranch(branchInfo);
            if (queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("grant_menu_to_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult grantMenuToUser(cp_user_grant_menu userGrantMenu)
        {
            userGrantMenu.make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            queryResult = _usersRepository.grant_menu_to_user(userGrantMenu);
            if (queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("create_api_access_log")]
        public IActionResult createApiAccessLog(cp_api_access_history cpApiAccess)
        {
            queryResult = _logRepository.create_api_access_history(cpApiAccess);
            return Ok(string.Empty);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_api_access_history")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_api_access_history()
        {
            List<cp_api_access_history> apiAccessHistories = new List<cp_api_access_history>();
            apiAccessHistories = _logRepository.get_Api_Access_Histories();
            if (apiAccessHistories.Count > 0)
                BadRequest("No Data Found!");
            return Ok(apiAccessHistories);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_user_access_history/{id}")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_user_access_history(string id)
        {
            List<cp_api_access_history> apiAccessHistories = new List<cp_api_access_history>();
            apiAccessHistories = _logRepository.get_Api_Access_Histories().Where(a => a.user_name == id).ToList();
            if (apiAccessHistories.Count > 0)
                BadRequest("No Data Found!");
            return Ok(apiAccessHistories);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_module_by_user")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_module_by_user(string _user_id)
        {
            List<cp_module_info> userModulelIst = new ();
             userModulelIst = _usersRepository.get_module_by_user(_user_id);
            if (userModulelIst.Count > 0)
                NotFound("No Data Found!");
            return Ok(userModulelIst);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_menu_by_user")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_menu_by_user(string _user_id)
        {
            string ModuleId = HttpContext.Request.Headers["module_id"];

            if (string.IsNullOrEmpty(ModuleId))
                NotFound("Module Id not Found!");

            List<cp_menu_master> userMenulIst = new();
            userMenulIst = _usersRepository.get_menu_by_user(_user_id, ModuleId);
            if (userMenulIst.Count == 0)
                NotFound("No Data Found!");
            return Ok(userMenulIst);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_user_department")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_user_department(cp_department_info Department_Info)
        {
            string userName = User.Identity.Name;
            if (string.IsNullOrEmpty(userName))
                NotFound("User not Found!");

            List<cp_department_info> _department_info = new();
            _department_info = _usersRepository.get_user_department(Department_Info);
            if (_department_info.Count == 0)
                NotFound("No Data Found!");
            return Ok(_department_info);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_user_designation")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_user_designation(cp_employee_designation Employee_Designation)
        {
            string userName = User.Identity.Name;
            if (string.IsNullOrEmpty(userName))
                NotFound("User not Found!");

            List<cp_employee_designation>  _employee_designations = new();
            _employee_designations = _usersRepository.get_user_designation(Employee_Designation);
            if (_employee_designations.Count == 0)
                NotFound("No Data Found!");
            return Ok(_employee_designations);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_department_by_user")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_department_by_user(string _user_name)
        {
            List<cp_department_info> _department_info = new();
            _department_info = _usersRepository.get_user_department(_user_name);
            if (_department_info.Count == 0)
                NotFound("No Data Found!");
            return Ok(_department_info);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_designation_by_user")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_designation_by_user(string _user_name)
        {            
            List<cp_employee_designation> _employee_designations = new();
            _employee_designations = _usersRepository.get_user_designation(_user_name);
            if (_employee_designations.Count == 0)
                NotFound("No Data Found!");
            return Ok(_employee_designations);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_branch_by_user")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_branch_by_user(string _user_name)
        {
            List<cp_branch_info> _branch_info = new();
            _branch_info = _usersRepository.get_branch_by_user(_user_name);
            if (_branch_info.Count == 0)
                NotFound("No Data Found!");
            return Ok(_branch_info);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("grant_menu_to_role")]
        [Authorize(Policy = "AdminManagerAccess")]
        public IActionResult grant_menu_to_role(cp_role_grant_menu role_grant_menu)
        {
            queryResult = _usersRepository.grant_menu_to_role(role_grant_menu);
            if (queryResult.error_msg != null)
                BadRequest(queryResult.error_msg);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/
    }
}
