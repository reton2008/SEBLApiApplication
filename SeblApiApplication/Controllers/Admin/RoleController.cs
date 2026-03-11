using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : Controller
    {
        private RoleManager<IdentityRole> roleManager;

        public RoleController(RoleManager<IdentityRole> roleMgr)
        {
            roleManager = roleMgr;
        }

        //******************************************************************************************
        //	                                                                                      //
        //	                    Designation Creation, Update, Delete Api                           //
        //	                                                                                      //
        //******************************************************************************************

        private void Errors(IdentityResult result)
        {
            foreach (IdentityError error in result.Errors)
                ModelState.AddModelError("", error.Description);
        }

        [HttpGet("get_roles")]
        [Authorize(Policy = "UserAccess")]
        public IActionResult GetRoles()
        {
            var Roles = roleManager.Roles.ToList();
            return Ok(Roles);
        }

        [HttpPost("create_role")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> CreateRole([Required] string name)
        {
            if (ModelState.IsValid)
            {
                IdentityResult result = await roleManager.CreateAsync(new IdentityRole(name));
                if (!result.Succeeded)
                    return BadRequest(result);
            }
            return Ok(name + " - Role created successfully!!");
        }

        [HttpPost("update_role")]
        [Authorize(Policy = "AdminManagerAccess")]
        public async Task<IActionResult> UpdateRole(AdminRole roles)
        {
            IdentityRole role = await roleManager.FindByIdAsync(roles.Id);
            if (role != null)
            {
                role.Name = roles.Name;
                IdentityResult result = await roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                    return BadRequest(result);
            }
            else
                return NotFound("No role found");
            return Ok("Role updated successfully!!");
        }

        [HttpPost("delete_role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRole(string id)
        {
            IdentityRole role = await roleManager.FindByIdAsync(id);
            if (role != null)
            {
                IdentityResult result = await roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                    return BadRequest(result);
            }
            else
                return NotFound("No role found");
            return Ok("Role Deleted successfully!!");
        }

    }
}
