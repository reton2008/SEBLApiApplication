using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {       
        private readonly IBranchRepository _branchInfo;
        QueryResult queryResult = new QueryResult();
        string msg = string.Empty;
        public BranchController(IBranchRepository branchInfo)
        {
            _branchInfo = branchInfo;
        }

        //******************************************************************************************************************
        //	                                                                                                              //
        //	                                  Branch Creation, Update, Delete Api                                         //
        //	                                                                                                              //
        //******************************************************************************************************************



        /*******************************************************************************************************************/
        [HttpPost("create_branch")]
        [Authorize(Roles = "Admin")]
        public IActionResult createBranch(cp_branch_info cpBranchInfo)
        {
            cpBranchInfo.make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");
            queryResult = _branchInfo.createUpdateBranch(cpBranchInfo);              
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_branch_by_name")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getBranchByName(string name)
        {
            var Branch = _branchInfo.getBranchByName(name);
            if (Branch == null)
                return NotFound("Data not found.");

            return Ok(Branch);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_branch_by_id")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult getBranchByID(string id)
        {
            var Branch = _branchInfo.getBranchByID(id);
            if (Branch == null)
                return NotFound("Data not found.");

            return Ok(Branch);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_branch_list")]
        //[Authorize(Policy = "UserAccess")]
        //[EnableRateLimiting("fixed")]
        public IActionResult getBranchList()
        {
            var Branch = _branchInfo.getBranchList();
            if (Branch == null)
                return NotFound("Data not found.");

            return Ok(Branch);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("delete_branch_by_id")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteBranchById(string id)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");
            var BranchInfo = _branchInfo.getBranchByID(id);
            if (BranchInfo == null)
                NotFound("Branch " + id + " Not Found!");

            queryResult = _branchInfo.deleteBranchById(id, make_by);
            if (BranchInfo == null)
                BadRequest("Unable to Delete.");

            return Ok(queryResult);
        }
        /*******************************************************************************************************************/





        /*******************************************************************************************************************/
        [HttpPost("delete_branch_by_name")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteBranchByName(string name)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var BranchInfo = _branchInfo.getBranchByName(name);
            if (BranchInfo == null)
                NotFound("Branch " + name + " Not Found!");

            queryResult = _branchInfo.deleteBranchByName(name, make_by);
            if (BranchInfo == null)
                BadRequest("Unable to Delete.");

            return Ok(queryResult);
        }

        /*******************************************************************************************************************/
    }
}
