using AdminManagement.Models;
using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Repository.IRepository
{
    public interface IModuleRepository
    {
        List<cp_module_info> getModuleByName(string name);

        List<cp_module_info> getModuleByID(string id);

        List<cp_module_info> getModuleList();

        QueryResult createUpdateModule(cp_module_info moduleInfo);

        QueryResult deleteModuleById(string id, string make_by);

        QueryResult deleteModuleByName(string name, string make_by);

        QueryResult createUpdateModuleDocumentConfig(cp_document_upload_config cp_Document_Upload);

        List<cp_document_upload_config> getDocumentUploadConfigureList(string module_id);

        QueryResult create_update_application_roles(cp_application_roles _Application_Roles);

        List<cp_application_roles> get_application_roles_list(string _module_id, string _user_id);

        List<cp_application_roles> get_application_roles_by_id(string _role_id);
    }
}
