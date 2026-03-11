using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Models;

namespace CommonLibrary.Repository.IRepository
{
    public interface IGetLogedInUserInfo
    {
        LogedInUserInfo getLogedInUserInfo();

        string get_request_menu_id();

        string get_request_module_id();

        cp_logged_user_token getApiRequestMachcineInfo();
    }
}
