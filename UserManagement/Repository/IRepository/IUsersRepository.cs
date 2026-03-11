
using AdminManagement.Models;
using CommonLibrary.Models;
using cPointWebService.DTOs.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Models;

namespace UserManagement.Repository.IRepository
{
    public interface IUsersRepository
    {
        /********************************************************************************************************************/
        // Assiging Department
        QueryResult assignUserDepartment(cp_department_info departmentInfo);
        QueryResult assignUserDepartment(string permission_id, string UserId, string departmentId, string make_by, string _table_name, string _column_name, string _queue_id);
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        // Assiging Designation
        QueryResult assignUserDesignation(string permission_id, string UserId, string departmentId, string make_by, string _table_name, string _column_name, string _queue_id);
        QueryResult assignUserDesignation(cp_employee_designation employeeDesignation);
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        // Assiging Branch
        QueryResult assignUserBranch(string permission_id, string UserId, string departmentId, string make_by, string _table_name, string _column_name, string _queue_id);
        QueryResult assignUserBranch(cp_branch_info branchInfo);
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        // Assiging Module
        QueryResult removeUserModule(string permission_id, string UserId, string moduleId, string role_id, string make_by, string _table_name, string _column_name, string _queue_id);
        QueryResult assignUserModule(string permission_id, string UserId, string moduleId, string role_id, string make_by, string _table_name, string _column_name, string _queue_id);
        QueryResult assignUserModule(cp_module_info moduleInfo);
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        // Assiging Module
        QueryResult grant_menu_to_user(cp_user_grant_menu grantMenu);

        QueryResult grant_menu_to_role(cp_role_grant_menu role_grant_menu);

        /********************************************************************************************************************/



        /********************************************************************************************************************/
        /*********************************** Get User Assigned Informration *************************************************/
        /********************************************************************************************************************/

        //Get module list by user
        List<cp_module_info> get_module_by_user(string _user_name);

        //Get menu list by user
        List<cp_menu_master> get_menu_by_user(string _user_name, string module_id);
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        //Get user assigned department
        List<cp_department_info> get_user_department(cp_department_info Department_Info);
        List<cp_department_info> get_user_department(string _user_name);
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        //Get user assigned designation
        List<cp_employee_designation> get_user_designation(cp_employee_designation Employee_Designation);
        List<cp_employee_designation> get_user_designation(string _user_name);
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        //Get branch info by user prmission
        List<cp_branch_info> get_branch_by_user(string _user_name);
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        QueryResult unlock_user(string _user_id);
        /********************************************************************************************************************/




        /********************************************************************************************************************/
        QueryResult create_user_token(UserDto userDto);
        QueryResult create_logged_user_token(cp_logged_user_token _cp_logged_user);
        cp_logged_user_token get_user_token();
        cp_logged_user_token get_logged_user_token(cp_logged_user_token _cp_logged_user);
        QueryResult delete_user_token();
        QueryResult delete_logged_user_token(cp_logged_user_token _cp_logged_user);

    }/********************************************************************************************************************/
}
