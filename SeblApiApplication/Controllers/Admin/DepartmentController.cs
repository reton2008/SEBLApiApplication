using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {       
        private readonly IDepartmentRepository _deptInfo;
        QueryResult queryResult = new();
        string msg = string.Empty;

        public DepartmentController(IDepartmentRepository deptInfo)
        {
            _deptInfo = deptInfo;
        }

        //******************************************************************************************************************
        //	                                                                                                              //
        //	                                Department Creation, Update, Delete Api                                       //
        //	                                                                                                              //
        //******************************************************************************************************************


        /*******************************************************************************************************************/
        [HttpPost("create_department")]
        //[Authorize(Roles = "Admin")]
        public IActionResult createDepartment(cp_department_info cpDepartmentInfo)
        {
            queryResult = _deptInfo.createUpdateDepartment(cpDepartmentInfo);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_department_by_name")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getDepartmentByName(string name)
        {
            var department = _deptInfo.getDepartmentByName(name);
            if (department == null)
                return NotFound("Data not found.");

            return Ok(department);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_department_by_id")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult getDepartmentByID(string id)
        {
            var department = _deptInfo.getDepartmentByID(id);
            if (department == null)
                return NotFound("Data not found.");

            return Ok(department);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_department_list")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult getDepartmentList()
        {
            var department = _deptInfo.getDepartmentList();
            if (department == null)
                return NotFound("Data not found.");

            return Ok(department);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("delete_department_by_id")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteDepartmentById(string id)
        {
            var departmentInfo = _deptInfo.getDepartmentByID(id);
            if (departmentInfo == null)
                NotFound("Deparment ID: " + id + " Not Found!");

            queryResult = _deptInfo.deleteDepartById(id);

            return Ok(queryResult);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("delete_department_by_name")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteDepartmentByName(string name)
        {
            var departmentInfo = _deptInfo.getDepartmentByName(name);
            if (departmentInfo == null)
                NotFound("Deparment " + name + " Not Found!");

            queryResult = _deptInfo.deleteDepartByName(name);
            return Ok(queryResult);
        }
        /*******************************************************************************************************************/
    }
}
