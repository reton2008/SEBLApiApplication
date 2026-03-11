using cPointWebService.DTOs.Account;
using UserManagement.Models;
using cPointWebService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using LogInManagement.Repository.IRepository;
using UserManagement.Repository.IRepository;
using CommonLibrary.Repository.IRepository;
using CommonLibrary.Models;
using CommonLibrary.Constants;
using AdminManagement.Models;
using UserManagement.Repository;
using AdminManagement.Repository.IRepository;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using AuthorizationManagement.Repository.IRepository;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        //******************************************************************************************
        ///     Controller File : AccountController
        ///		Author          : Atikur Rahaman
        ///		Purpose         : Used for Account Related Controlling
        ///		Creation        : 07/11/2023
        ///		====================================================================================
        ///		Modification History
        ///		Author	 Date        Description of change
        ///		
        //******************************************************************************************

        private readonly JWTService _jwtService;
        private readonly SignInManager<Users> _signInManager;
        private readonly UserManager<Users> _userManager;
        private readonly ILdapAdServerRepository _adService;
        private readonly IUsersRepository _usersRepository;
        private readonly IApiSecurityRepository _apiSecurity;
        private readonly IModuleRepository _moduleRepository;
        private readonly IAuthorizationRepository _authorizationRepository;
        QueryResult queryResults = new();

        public AccountController(JWTService jwtService, 
            SignInManager<Users> signInManager, 
            UserManager<Users> userManager,
            ILdapAdServerRepository adService,
            IUsersRepository usersRepository,
            IApiSecurityRepository apiSecurity,
            IModuleRepository moduleRepository,
            IAuthorizationRepository authorizationRepository)
        {
            _jwtService = jwtService;
            _signInManager = signInManager;
            _userManager = userManager;
            _adService = adService;
            _usersRepository = usersRepository;
            _apiSecurity = apiSecurity;
            _moduleRepository = moduleRepository;
            _authorizationRepository = authorizationRepository;
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("register")]
        [Authorize(Policy = "AdminManagerAccess")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (await CheckEmailExistsAsync(model.Email))
            {
                queryResults.error_msg = $"An existing account is using {model.Email}, email addres. Please try with another email address";
                return Ok(queryResults);
            }
            string Make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var userToAdd = new Users
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName.ToLower(),
                Email = model.Email.ToLower(),
                IsAdUser = model.IsAdUser,
                EmailConfirmed = true,
                MAKE_BY = Make_by,
                MAKE_DT = DateTime.Now,
                AUTH_STATUS_ID = GlobalConstants.c_auth_status_unauthorized

            };
            //Adding salt to password
            model.Password = _apiSecurity.addingSaltString(model.Password);
            // creates a user inside our AspNetUsers table inside our database
            var result = await _userManager.CreateAsync(userToAdd, model.Password);
          
            if (result.Succeeded)
            {
                // Create Authorization log
                queryResults.result_guid = userToAdd.FirstName + " " + userToAdd.LastName;
                queryResults.result_id = _authorizationRepository.get_rowid_by_table_name_column(@"""AspNetUsers""",@"""Id""", userToAdd.Id).result_id;
                queryResults = _authorizationRepository.CreateAuthorizationLog(string.Empty, Guid.Empty, string.Empty, @"""AspNetUsers""",
                    string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, 1, string.Empty, string.Empty, queryResults);
                
                // Assigning Role To User 
                if (!string.IsNullOrEmpty(model.RoleId)) 
                {
                    var _role_information = _moduleRepository.get_application_roles_by_id(model.RoleId);
                    var resultRole = await _userManager.AddToRoleAsync(userToAdd, _role_information[0].api_access_role);
                    if (!resultRole.Succeeded)
                        queryResults.error_msg = result.Errors.ToString();
                }

                // Assigning Claim To User 
                await _userManager.AddClaimsAsync(userToAdd, new Claim[]
                {
                    new Claim(ClaimTypes.Name, userToAdd.UserName),
                    new Claim(ClaimTypes.Email, userToAdd.Email)
                });

                // Assign Deparment to User
                queryResults = _usersRepository.assignUserDepartment(string.Empty,userToAdd.Id, model.DepartmentId, Make_by, "cp_user_department","ID", queryResults.result_guid);

                // Assign Designation to User
                queryResults = _usersRepository.assignUserDesignation(string.Empty, userToAdd.Id, model.DesignationId, Make_by, "cp_user_designation", "ID", queryResults.result_guid);

                // Assign branch to User
                queryResults = _usersRepository.assignUserBranch(string.Empty, userToAdd.Id, model.BranchId, Make_by, "cp_user_branch", "ID", queryResults.result_guid);

                // Assign Module to User
                queryResults = _usersRepository.assignUserModule(string.Empty, userToAdd.Id, model.ModuleId, model.RoleId, Make_by, "cp_user_module", "ID", queryResults.result_guid);

                queryResults.result_id = userToAdd.UserName;
                queryResults.status_code = GlobalConstants.c_status_insert.ToString();
                var users = await _userManager.FindByNameAsync(userToAdd.UserName);
                if (users != null) 
                {
                    await _userManager.ResetAccessFailedCountAsync(users);
                    await _userManager.SetLockoutEndDateAsync(users, null);
                    await _userManager.SetLockoutEnabledAsync(users, false);
                }
            }


            if (!result.Succeeded)
                queryResults.error_msg = result.Errors.ToString();

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("search_user_from_ad")]
        public async Task<ActionResult<Users>> searchUserFromAd(string userName)
        {
            var users = await _adService.searchUserFromAd(userName);
            if (users == null)
            {
                return NotFound("Data Not Found!");
                
            }
            return Ok(users); 
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("check_user_exist")]
        public async Task<ActionResult<Users>> checkUserExist(string userName)
        {
            var users = await _userManager.FindByNameAsync(userName);
            var user_name = users.UserName;
            
            if (users == null)
            {
                user_name = string.Empty;
            }
            return Ok(user_name); 
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("lock_user/{id}")]
        [Authorize(Policy = "AdminManagerAccess")]
        public async Task<IActionResult> lockUser(string id)
        {
            var user = await _userManager.FindByNameAsync(id);
            if (user == null) return NotFound("User not found.");

            await _userManager.SetLockoutEnabledAsync(user, true);
            return Ok(user.UserName + " - locked successfully!!");
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("unlock_user")]
        [Authorize(Policy = "AdminManagerAccess")]
        public async Task<IActionResult> unlockUser(string _user_id)
        {
            var user = await _userManager.FindByNameAsync(_user_id);
            if (user == null) return NotFound("User not found.");

            await _userManager.ResetAccessFailedCountAsync(user);
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.SetLockoutEnabledAsync(user, false);
            _usersRepository.unlock_user(_user_id);

            return Ok(user.UserName + " - unlocked successfully!!");
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("change_password")]
        [Authorize(Policy = "UserAccess")]
        public async Task<IActionResult> change_password(cp_change_password _Change_Password)
        {
            var user = await _userManager.FindByNameAsync(_Change_Password.user_id);
            if (user == null) return NotFound("User not found.");
            if (_Change_Password.new_password == _Change_Password.confirm_password) 
            {
                string _encrypt_current_pass = _apiSecurity.addingSaltString(_Change_Password.old_password);
                string _encrypt_new_pass = _apiSecurity.addingSaltString(_Change_Password.new_password);
                await _userManager.ChangePasswordAsync(user, _encrypt_current_pass, _encrypt_new_pass);
            }
            return Ok(user.UserName + " - Password Changed successfully!!");
        }
        /*******************************************************************************************************************/


        /*******************************************************************************************************************/
        #region Private Helper Methods
        private async Task<bool> CheckEmailExistsAsync(string email)
        {
            return await _userManager.Users.AnyAsync(x => x.Email == email.ToLower());
        }
        #endregion
        /*******************************************************************************************************************/

    }
}
