using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using cPointWebService.DTOs.Account;
using cPointWebService.Services;
using LogInManagement.Model;
using LogInManagement.Repository.IRepository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using System.Security.Claims;
using UserManagement.Models;
using UserManagement.Repository.IRepository;
using Newtonsoft.Json.Linq;
using CommonLibrary.Constants;
using CommonLibrary.Repository;
using AuthorizationManagement.Repository.IRepository;

namespace cPointWebService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        //******************************************************************************************
        ///     Controller File : LoginController
        ///		Author          : Atikur Rahaman
        ///		Purpose         : Used for System login, Active Directory Login and Logout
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
        private readonly IApiSecurityRepository _apiSecurity;
        private readonly IConfiguration _configuration;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        private readonly IUsersRepository _usersRepository;
        private readonly IAuthorizationRepository _authorizationRepository;
        QueryResult queryResults = new();

        public LoginController(JWTService jwtService,
            SignInManager<Users> signInManager,
            UserManager<Users> userManager,
            ILdapAdServerRepository adService,
            IApiSecurityRepository apiSecurity,
            IConfiguration configuration,
            IUsersRepository usersRepository,
            IGetLogedInUserInfo getLogedInUserInfo,
            IAuthorizationRepository authorizationRepository)
        {
            _jwtService = jwtService;
            _signInManager = signInManager;
            _userManager = userManager;
            _adService = adService;
            _apiSecurity = apiSecurity;
            _configuration = configuration;
            _usersRepository = usersRepository;
            _getLogedInUserInfo = getLogedInUserInfo;
            _authorizationRepository = authorizationRepository;
        }
        /********************************************************************************************************************/
        //[Authorize]
        [HttpGet("refresh-user-token")]        
        public async Task<ActionResult<UserDto>> RefreshUserToken()
        {

            var user = await _userManager.FindByNameAsync(User.FindFirst(ClaimTypes.Name)?.Value);
            var branch_id = _authorizationRepository.get_single_column_by_table_name_column("cp_user_branch", "USER_ID", user.Id, "BRANCH_ID");
            var dept_id = _authorizationRepository.get_single_column_by_table_name_column("cp_user_department", "USER_ID", user.Id, "DEPARTMENT_ID");
            var designation = _authorizationRepository.get_single_column_by_table_name_column("cp_user_designation", "USER_ID", user.Id, "DESIGNATION_ID");
            var cbs_user_id = _authorizationRepository.get_single_column_by_table_name_column("cp_user_cbs_info", "USER_ID", user.Id, "CBS_USER_ID");
            var logincredentials = await CreateApplicationUserDto(user, branch_id, dept_id, designation, cbs_user_id);


            var check_user_ip = _authorizationRepository.get_single_column_by_table_name_column("Cp_Logged_User_Token", "USER_NAME", user.UserName, "LOCAL_IP");
            if (!string.IsNullOrEmpty(check_user_ip))
            {
                if (check_user_ip != _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip.ToString())
                {
                    queryResults.error_msg = "Unable to check your Token, sign in attempted from multiple IP.";
                    return Ok(queryResults);
                }
            }

            //var token = logincredentials;
            //HttpContext.Response.Cookies.Append("CZBAuth", token.JWT.ToString(), new CookieOptions
            //{
            //    HttpOnly = true,
            //    SameSite = SameSiteMode.None,
            //    Secure = true,
            //    Domain = GlobalConstants.control_center_ui,
            //    Expires = DateTime.UtcNow.AddMinutes(15)
            //});
            _usersRepository.create_user_token(logincredentials);
            return Ok(logincredentials);

        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        [HttpPost("login")]
        [EnableRateLimiting("fixed")]
        public async Task<ActionResult<UserDto>> Login(LoginDto model)
        {

            var check_user_ip = _authorizationRepository.get_single_column_by_table_name_column("Cp_Logged_User_Token", "USER_NAME", model.UserName, "LOCAL_IP");
            if (!string.IsNullOrEmpty(check_user_ip)) 
            {
                if (check_user_ip != _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip.ToString()) 
                {
                    queryResults.error_msg = "You are already logged in from - " + check_user_ip;
                    return Ok(queryResults);
                }
            }

            // Check If User logged in user login from different IP
            var loggedin_user = _usersRepository.get_user_token();
            if (loggedin_user.jwt_token != "" || !string.IsNullOrEmpty(loggedin_user.jwt_token))
            {
                if (loggedin_user.local_ip != _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip.ToString())
                {
                    //Print to check data
                    //var filePath = @"D:\mamu.txt";
                    //System.IO.File.WriteAllText(filePath, loggedin_user.result_id);

                    queryResults.error_msg = "Same user cannot log in from multiple IPs simultaneously.";
                    return Ok(queryResults); 
                }
                if (model.UserName != loggedin_user.user_name) 
                {
                    queryResults.error_msg = loggedin_user.user_name + " already logged in from this IP.";
                    return Ok(queryResults);
                }
            }
            _usersRepository.delete_user_token();
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null) 
            {
                queryResults.error_msg = "Invalid username or password";
                return Ok(queryResults);
            }
            if (user.LockoutEnd != null && user.LockoutEnd > DateTime.Now)
            {
                DateTime convertion = Convert.ToDateTime(user.LockoutEnd.ToString());
                queryResults.error_msg = "Your account is Locked till - " + convertion.ToLongDateString() + " " + convertion.ToLongTimeString();
                return Ok(queryResults);
            }
            if (user.LockoutEnabled == true)
            {
                queryResults.error_msg = "Your account is Disabled by Administrator!";
                return Ok(queryResults);
            }
            if (user.EmailConfirmed == false) 
            {
                queryResults.error_msg = "Please confirm you email";
                return Ok(queryResults);
            } 
            //Adding salt to password

            model.Password = _apiSecurity.addingSaltString(model.Password);
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    DateTime convertion = Convert.ToDateTime(user.LockoutEnd.ToString());
                    queryResults.error_msg = "Your account is Locked till - " + convertion.ToLongDateString() + " " + convertion.ToLongTimeString();
                    return Ok(queryResults);
                }
                else
                {
                    await _userManager.AccessFailedAsync(user);
                    user = await _userManager.FindByNameAsync(model.UserName);
                    // Lock Account If user attempts three continous login 
                    if (user.AccessFailedCount > 3)
                    {
                        await _userManager.SetLockoutEndDateAsync(user, DateTime.Now.AddMinutes(10));
                        await _userManager.SetLockoutEnabledAsync(user, false);
                        queryResults.error_msg = "Your account is lock due to Login failed.";
                        return Ok(queryResults);
                    }
                }
                queryResults.error_msg = "Invalid username or password";
                return Ok(queryResults);
            }
            else 
            {
                await _userManager.ResetAccessFailedCountAsync(user);
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.SetLockoutEnabledAsync(user, false);
                var branch_id   = _authorizationRepository.get_single_column_by_table_name_column("cp_user_branch", "USER_ID", user.Id, "BRANCH_ID");
                var dept_id     = _authorizationRepository.get_single_column_by_table_name_column("cp_user_department", "USER_ID", user.Id, "DEPARTMENT_ID");
                var designation = _authorizationRepository.get_single_column_by_table_name_column("cp_user_designation", "USER_ID", user.Id, "DESIGNATION_ID");
                var cbs_user_id = _authorizationRepository.get_single_column_by_table_name_column("cp_user_cbs_info", "USER_ID", user.Id, "CBS_USER_ID");
                var logincredentials = await CreateApplicationUserDto(user, branch_id, dept_id, designation, cbs_user_id);
                _usersRepository.create_user_token(logincredentials);
                //HttpContext.Response.Cookies.Append("CZBAuth", logincredentials.JWT.ToString(), new CookieOptions
                //{
                //    HttpOnly = true,
                //    SameSite = SameSiteMode.None,
                //    Secure = true,
                //    Domain = GlobalConstants.control_center_ui,
                //    Expires = DateTime.UtcNow.AddMinutes(15)
                //});
                return Ok(logincredentials);
            }



        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        [HttpPost("loginWithAd")]
        public async Task<ActionResult<UserDto>> LoginWithAd(LoginDto model)
        {

            var check_user_ip = _authorizationRepository.get_single_column_by_table_name_column("Cp_Logged_User_Token", "USER_NAME", model.UserName, "LOCAL_IP");
            if (!string.IsNullOrEmpty(check_user_ip))
            {
                if (check_user_ip != _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip.ToString())
                {
                    queryResults.error_msg = "You are already logged in from - " + _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip.ToString();
                    return Ok(queryResults);
                }
            }


            // Check If User logged in user login from different IP
            var loggedin_user = _usersRepository.get_user_token();
            if (loggedin_user.jwt_token != "" || !string.IsNullOrEmpty(loggedin_user.jwt_token))
            {
                if (loggedin_user.local_ip != _getLogedInUserInfo.getApiRequestMachcineInfo().local_ip.ToString())
                {
                    queryResults.error_msg = "Same user cannot log in from multiple IPs simultaneously.";
                    return Ok(queryResults);
                }
                if (model.UserName != loggedin_user.user_name)
                {
                    queryResults.error_msg = loggedin_user.user_name + " already logged in from this IP.";
                    return Ok(queryResults);
                }
            }

            _usersRepository.delete_user_token();
            var users = await _userManager.FindByNameAsync(model.UserName);
            if (users == null)
            {
                queryResults.error_msg = "Unregistered User.";
                return Ok(queryResults);
            }
            var Aduser = await _adService.Login(model.UserName, model.Password);
            if (Aduser == null)
            {
                await _userManager.AccessFailedAsync(users);
                users = await _userManager.FindByNameAsync(model.UserName);
                // Lock Account If user attempts three continous login 
                if (users.AccessFailedCount > 3)
                {
                    await _userManager.SetLockoutEndDateAsync(users, DateTime.Now.AddMinutes(10));
                    await _userManager.SetLockoutEnabledAsync(users, false);
                    queryResults.error_msg = "Your account is lock due to Login failed.";
                    return Ok(queryResults);
                }
                queryResults.error_msg = "Invalid username or password";
                return Ok(queryResults);
            }
            if (!string.IsNullOrEmpty(Aduser.UserName))
            {
                var user = await _userManager.FindByNameAsync(Aduser.UserName);
                if (user.LockoutEnd != null && user.LockoutEnd > DateTime.Now)
                {
                    DateTime convertion = Convert.ToDateTime(user.LockoutEnd.ToString());
                    queryResults.error_msg = "Your account is Locked till - " + convertion.ToLongDateString() + " " + convertion.ToLongTimeString();
                    return Ok(queryResults);
                }
                if (user.LockoutEnabled == true)
                {
                    queryResults.error_msg = "Your account is Disabled by Administrator!";
                    return Ok(queryResults);
                }
                var branch_id = _authorizationRepository.get_single_column_by_table_name_column("cp_user_branch", "USER_ID", user.Id, "BRANCH_ID");
                var dept_id = _authorizationRepository.get_single_column_by_table_name_column("cp_user_department", "USER_ID", user.Id, "DEPARTMENT_ID");
                var designation = _authorizationRepository.get_single_column_by_table_name_column("cp_user_designation", "USER_ID", user.Id, "DESIGNATION_ID");
                var cbs_user_id = _authorizationRepository.get_single_column_by_table_name_column("cp_user_cbs_info", "USER_ID", user.Id, "CBS_USER_ID");
                var loginCredentials = await CreateApplicationUserDto(user, branch_id, dept_id, designation, cbs_user_id);
                _usersRepository.create_user_token(loginCredentials);
                //HttpContext.Response.Cookies.Append("CZBAuth", loginCredentials.JWT.ToString(), new CookieOptions
                //{
                //    HttpOnly = true,
                //    SameSite = SameSiteMode.None,
                //    Secure = true,
                //    Domain = GlobalConstants.control_center_ui,
                //    Expires = DateTime.UtcNow.AddMinutes(15)
                //});
                return Ok(loginCredentials);
            }
            queryResults.error_msg = "Invalid username or password";
            return Ok(queryResults);
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        #region Private Helper Methods
        private async Task<UserDto> CreateApplicationUserDto(Users user, string branch_id, string dept_id, string designation, string cbs_user_id)
        {
            return new UserDto
            {
                UserId = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                BranchId = branch_id,
                DeptId = dept_id,
                designationId = designation,
                cbs_user_id = cbs_user_id,
                JWT = await _jwtService.CreateJWT(user, branch_id, dept_id, designation, cbs_user_id),
            };
        }
        /********************************************************************************************************************/





        /********************************************************************************************************************/
        private async Task<bool> CheckEmailExistsAsync(string email)
        {
            return await _userManager.Users.AnyAsync(x => x.Email == email.ToLower());
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        [HttpPost("check_ad_user")]
        public async Task<int> check_ad_user(string user_id) 
        {
            var user = await _userManager.FindByNameAsync(user_id);
            if (user != null)
            {
                return user.IsAdUser;
            }
            return 0;
        }
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        [HttpGet("get_user_token")]
        public QueryResult get_user_token()
        {
            QueryResult queryResults = new();
            cp_logged_user_token _logged_user_token = new cp_logged_user_token();
            _logged_user_token = _usersRepository.get_user_token();
            if (_logged_user_token.jwt_token != null) 
            {
                queryResults.result_id = _logged_user_token.jwt_token;
            }

            return queryResults;
        }
        /********************************************************************************************************************/





        /********************************************************************************************************************/
        [HttpPost("logout")]
        public async Task<QueryResult> logout()
        {
            QueryResult queryResults = new();
            //await _signInManager.SignOutAsync();
            //await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            queryResults = _usersRepository.delete_user_token();
            HttpContext.Response.Cookies.Delete("SSOAuth", new CookieOptions
            {
                Domain = GlobalConstants.control_center_ui,
                Secure = true
            });
            _usersRepository.delete_user_token();
            queryResults.error_msg = "Logout Successfully";
            return queryResults;
        }
        /********************************************************************************************************************/
        #endregion
    }
}
