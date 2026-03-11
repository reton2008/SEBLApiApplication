using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : Controller
    {
        private readonly IDesignationRepository _designationInfo;
        QueryResult queryResult = new();
        string msg = string.Empty;
        public DesignationController(IDesignationRepository designationInfo)
        {
            _designationInfo = designationInfo;
        }


        //******************************************************************************************************************
        //	                                                                                                              //
        //	                                 Designation Creation, Update, Delete Api                                     //
        //	                                                                                                              //
        //******************************************************************************************************************



        /*******************************************************************************************************************/
        [HttpPost("create-designation")]
        [Authorize(Roles = "Admin")]
        public IActionResult createDesignation(cp_employee_designation cpdesignationInfo)
        {
            cpdesignationInfo.make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");
            queryResult = _designationInfo.createUpdateDesignation(cpdesignationInfo);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/

        [HttpGet("get-designation_by_name")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getDesignationByName(string name)
        {
            var department = _designationInfo.getDesignationByName(name);
            if (department == null)
                return NotFound("Data not found.");

            return Ok(department);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get-designation_by_id")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getDesignationByID(string id)
        {
            var department = _designationInfo.getDesignationByID(id);
            if (department == null)
                return NotFound("Data not found.");

            return Ok(department);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get-designation_list")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getDesignationList()
        {
            var department = _designationInfo.getDesignationList();
            if (department == null)
                return NotFound("Data not found.");

            return Ok(department);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("delete-designation_by_id")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteDesignationById(string id)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var departmentInfo = _designationInfo.getDesignationByID(id);
            if (departmentInfo == null)
                NotFound("Deparment " + id + " Not Found!");

            queryResult = _designationInfo.deleteDesignationById(id, make_by);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("delete-designation_by_name")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteDesignationByName(string name)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var departmentInfo = _designationInfo.getDesignationByName(name);
            if (departmentInfo == null)
                NotFound("Deparment " + name + " Not Found!");

            queryResult = _designationInfo.deleteDesignationByName(name, make_by);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/

    }
}
