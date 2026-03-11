 using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Models;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModuleController : ControllerBase
    {
        private readonly IModuleRepository _moduleRepository;
        QueryResult queryResults = new();
        List<cp_module_info> module_Infos = new List<cp_module_info>();

        public ModuleController(IModuleRepository moduleRepository)
        {
            _moduleRepository = moduleRepository;
        }


        //*****************************************************************************************************************
        //	                                                                                                             //
        //	                         Module Information Creation, Update, Delete Api                                     //
        //	                                                                                                             //
        //******************************************************************************************************************



        /*******************************************************************************************************************/
        [HttpPost("create_module_info")]
        [Authorize(Roles = "Admin")]
        public IActionResult createModuleInfo(cp_module_info moduleInfo)
        {
            moduleInfo.make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var departmentInfo = _moduleRepository.getModuleByName(moduleInfo.module_name);
            if (departmentInfo.Count() > 0)
                BadRequest("Module already Exists!");

            if (departmentInfo.Count() == 0)
            {
                queryResults = _moduleRepository.createUpdateModule(moduleInfo);                
            }           

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("update_module_info")]
        [Authorize(Roles = "Admin")]
        public IActionResult updateModuleInfo(cp_module_info moduleInfo)
        {
            var module = _moduleRepository.getModuleByID(moduleInfo.module_id);
            if (module.Count() != 0)
                BadRequest("Module not found!");

            if (module.Count() > 0)
            {
                queryResults = _moduleRepository.createUpdateModule(moduleInfo);
            }

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_module_by_name")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getModuleByName(string name)
        {
            var module = _moduleRepository.getModuleByName(name);
            if (module == null)
                return NotFound("Data not found.");

            return Ok(module);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_module_by_id")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getModuleByID(string id)
        {
            var module = _moduleRepository.getModuleByID(id);
            if (module == null)
                return NotFound("Data not found.");

            return Ok(module);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_module_by_shortName")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_module_by_shortName(string shortName)
        {
            module_Infos = _moduleRepository.getModuleList();
            module_Infos = module_Infos.Where(employee => employee.module_short_name == shortName).ToList();
            if (module_Infos == null)
                return NotFound("Data not found.");

            return Ok(module_Infos);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_module_list")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getModuleList()
        {
            var module = _moduleRepository.getModuleList();
            if (module == null)
                return NotFound("Data not found.");

            return Ok(module);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("delete_module_by_id")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteModuleById(string id)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var module = _moduleRepository.getModuleByID(id);
            if (module == null)
                NotFound("Module " + id + " Not Found!");

            queryResults = _moduleRepository.deleteModuleById(id, make_by);

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("delete_module_by_name")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteModuleByName(string name)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var module = _moduleRepository.getModuleByName(name);
            if (module == null)
                NotFound("Module " + name + " Not Found!");

            queryResults = _moduleRepository.deleteModuleByName(name, make_by);

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("module_document_upload_configuration")]
        [Authorize(Roles = "Admin")]
        public IActionResult moduleDocumentUploadConfiguration(cp_document_upload_config cp_Document_Upload)
        {

            queryResults = _moduleRepository.createUpdateModuleDocumentConfig(cp_Document_Upload);

            return Ok(queryResults);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpGet("get_document_upload_configure_list")]
        [Authorize(Roles = "Admin")]
        public IActionResult getDocumentUploadConfigureList()
        {
            var results = _moduleRepository.getDocumentUploadConfigureList(string.Empty);
            return Ok(results);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_document_upload_configure_by_module")]
        [Authorize(Roles = "Admin")]
        public IActionResult getDocumentUploadConfigureByModule(string module_id)
        {
            var results = _moduleRepository.getDocumentUploadConfigureList(module_id);
            return Ok(results);
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("create_update_application_roles")]
        [Authorize(Roles = "Admin")]
        public IActionResult create_update_application_roles(cp_application_roles _Application_Roles)
        {
            queryResults = _moduleRepository.create_update_application_roles(_Application_Roles);
            return Ok(queryResults);
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_application_roles_list")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_application_roles_list()
        {
            var results = _moduleRepository.get_application_roles_list(string.Empty, string.Empty);
            return Ok(results);
        }
        /*******************************************************************************************************************/
        

        
        /*******************************************************************************************************************/
        [HttpGet("get_application_roles_by_module")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_application_roles_by_module(string _module_id)
        {
            var results = _moduleRepository.get_application_roles_list(_module_id, string.Empty);
            return Ok(results);
        }
        /*******************************************************************************************************************/
        
        
        
        /*******************************************************************************************************************/
        [HttpGet("get_application_roles_by_user")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult get_application_roles_by_user(string _module_id, string _user_id)
        {
            var results = _moduleRepository.get_application_roles_list(_module_id, _user_id);
            return Ok(results);
        }
        /*******************************************************************************************************************/


        /*******************************************************************************************************************/
        [HttpGet("get_application_roles_by_id")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult get_application_roles_by_id(string _role_id)
        {
            var results = _moduleRepository.get_application_roles_by_id(_role_id);
            if (results.Count == 0) 
            {
                queryResults.error_msg = "Role not found!";
                return Ok(queryResults);
            }
            return Ok(results);
        }
        /*******************************************************************************************************************/




    }
}
