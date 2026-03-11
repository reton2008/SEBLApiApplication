using AdminManagement.Models;
using AdminManagement.Repository;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Reflection;
using System.Xml.Linq;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : Controller
    {
        private readonly IMenuRepository _menuRepository;
        QueryResult queryResults = new();


        public MenuController(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        //**********************************************************************************************
        //	                                                                                          //
        //	                Apllication  Menu Information Creation, Update, Delete Api                //
        //	                                                                                          //
        //**********************************************************************************************


        /**********************************************************************************************/
        [HttpPost("create-menu")]
        [Authorize(Roles = "Admin")]
        public IActionResult createMenu(cp_menu_master menuInfo)
        {
            var MenuInformation = _menuRepository.getMenuByName (menuInfo.menu_title);
            if (MenuInformation.Count() > 0)
                BadRequest("Menu already Exists!");

            if (MenuInformation.Count() == 0)
            {
                menuInfo.make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");
                queryResults = _menuRepository.createUpdateMenu(menuInfo);
            }

            return Ok(queryResults);
        }

        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpPost("update-menu")]
        [Authorize(Roles = "Admin")]
        public IActionResult updateMenuInfo(cp_menu_master menuInfo)
        {
            var module = _menuRepository.getMenuById(menuInfo.menu_id);
            if (module.Count() == 0)
                BadRequest("Module not found!");

            if (module.Count() > 0)
            {
                queryResults = _menuRepository.createUpdateMenu(menuInfo);
            }

            return Ok(queryResults);
        }
        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpGet("get-menu_by_name")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getMenuByName(string name)
        {
            var module = _menuRepository.getMenuByName(name);
            if (module == null)
                return NotFound("Data not found.");

            return Ok(module);
        }
        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpGet("get-menu_by_id")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getMenuByID(string id)
        {
            var module = _menuRepository.getMenuById(id);
            if (module == null)
                return NotFound("Data not found.");

            return Ok(module);
        }
        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpGet("get-menu_list")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getMenuList()
        {
            var module = _menuRepository.getMenuList();
            if (module == null)
                return NotFound("Data not found.");

            return Ok(module);
        }

        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpPost("delete-menu_by_id")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteMenuById(string id)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var module = _menuRepository.getMenuById(id);
            if (module == null)
                NotFound("Module " + id + " Not Found!");

            queryResults = _menuRepository.deleteMenuById(id, make_by);

            return Ok(queryResults);
        }
        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpPost("delete-menu_by_name")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleteMenuByName(string name)
        {
            string make_by = User.Identity.Name ?? throw new ArgumentNullException("Please Login ! User Not Found.");

            var module = _menuRepository.getMenuByName(name);
            if (module == null)
                NotFound("Module " + name + " Not Found!");

            queryResults = _menuRepository.deleteMenuByName(name, make_by);

            return Ok(queryResults);
        }
        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpGet("get_user_menu")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult get_user_menu(string userName, string moduleId)
        {
            var menuResult = _menuRepository.get_user_menu(userName, moduleId);
            if (menuResult == null)
                NotFound("User Don't have any menu permission!");

            return Ok(menuResult);
        }
        /**********************************************************************************************/


        /**********************************************************************************************/
        [HttpGet("get_menu_list_by_module")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getMenuListByModule(string moduleId)
        {
            var menuResult = _menuRepository.get_menu_list_by_module(moduleId);
            if (menuResult == null)
                NotFound("Data Not Found!");

            return Ok(menuResult);
        }
        /**********************************************************************************************/
        
        
        
        
        /**********************************************************************************************/
        [HttpGet("get_menu_list_by_role")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_menu_list_by_role(string _module_id, string _role_id)
        {
            var menuResult = _menuRepository.get_menu_list_by_role(_module_id, _role_id);
            if (menuResult == null)
                NotFound("Data Not Found!");

            return Ok(menuResult);
        }
        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpGet("get_parent_menu_list")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult getParentMenuList(string ModuleId)
        {
            var menuResult = _menuRepository.getMenuList().Where(a => a.module_id == ModuleId && a.parent_menu_id == null);
            if (menuResult == null)
                NotFound("Data Not Found!");

            return Ok(menuResult);
        }
        /**********************************************************************************************/



        /**********************************************************************************************/
        [HttpGet("get_unassigned_menu_list")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_unassigned_menu_list(string _module_id, string _user_id)
        {
            var menuResult = _menuRepository.get_unassigned_menu_list(_module_id, _user_id);
            if (menuResult == null)
                NotFound("User Don't have any menu permission!");

            return Ok(menuResult);
        }
        /**********************************************************************************************/




        /**********************************************************************************************/
        [HttpGet("get_unassigned_menu_list_to_role")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult get_unassigned_menu_list_to_role(string _module_Id, string _role_id)
        {
            var menuResult = _menuRepository.get_unassigned_menu_list_to_role(_module_Id, _role_id);
            if (menuResult == null)
                NotFound("Data Not Found!");

            return Ok(menuResult);
        }
        /**********************************************************************************************/
    }
}
