using AdminManagement.Models;
using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Repository.IRepository
{
    public interface IMenuRepository
    {
        List<cp_menu_master> getMenuByName(string name);

        List<cp_menu_master> getMenuById(string id);

        List<cp_menu_master> getMenuList();

        QueryResult createUpdateMenu(cp_menu_master menuMaster);

        QueryResult deleteMenuById(string id, string make_by);

        QueryResult deleteMenuByName(string name, string make_by);

        List<cp_menu_master> get_user_menu(string userName, string moduleId);

        List<cp_menu_master> get_menu_list_by_module(string moduleId);

        List<cp_menu_master> get_unassigned_menu_list(string userName, string moduleId);

        List<cp_menu_master> get_menu_list_by_role(string _module_id,string _role_id);

        List<cp_menu_master> get_unassigned_menu_list_to_role(string userName, string moduleId);

    }
}
