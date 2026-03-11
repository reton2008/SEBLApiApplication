using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using AdminManagement.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using AdminManagement.Repository.IRepository;
using System.Security;

namespace cPointWebService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private RoleManager<IdentityRole> roleManager;
        private readonly IDepartmentRepository _deptInfo;
        private readonly IDesignationRepository _designationInfo;

        public AdminController(RoleManager<IdentityRole> roleMgr, IDepartmentRepository deptInfo
            , IDesignationRepository designationInfo)
        {
            roleManager = roleMgr;
            _deptInfo = deptInfo;
           _designationInfo = designationInfo;
        }       

    }
}
