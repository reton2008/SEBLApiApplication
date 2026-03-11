using AdminManagement.Models;
using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Models;
using UserManagement.Repository;
using UserManagement.Repository.IRepository;

namespace cPointWebService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : Controller
    {
        private readonly IProfileRepository _profileRepository;
        QueryResult queryResults = new();

        //******************************************************************************************************************
        ///     Controller File : ProfileController
        ///		Author          : Atikur Rahaman
        ///		Purpose         : Used for retrive and save user profile data
        ///		Creation        : 010/09/2023
        ///		============================================================================================================
        ///		Modification History
        ///		Author	 Date        Description of change
        ///		
        //******************************************************************************************************************



        public ProfileController(IProfileRepository profileRepository)
        {
            _profileRepository = profileRepository;
        }



        /*******************************************************************************************************************/
        [HttpGet("get_users_profile")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_users_profile(string user_id)
        {
            var usersProfile = _profileRepository.get_users_profile(user_id);
            if (usersProfile == null)
                NotFound("No Data Found!");
            return Ok(usersProfile);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("create_update_profile_info")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult createUpdateProfileInfo(cp_users_profile usersProfile)
        {
            usersProfile.make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            queryResults = _profileRepository.createUpdateProfile(usersProfile);

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_all_user_list")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getAllUserList()
        {
            List<cp_users_profile> usersProfile = new();
            usersProfile = _profileRepository.get_all_users_list(string.Empty);
            if (usersProfile == null)
                NotFound("No Data Found!");
            return Ok(usersProfile);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("update_profile_image")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult update_profile_image(string _image_queue_id, string _user_id)
        {
            List<cp_users_profile> usersProfile = new();
            queryResults = _profileRepository.update_profile_image(_image_queue_id, _user_id);

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/

    }
}
