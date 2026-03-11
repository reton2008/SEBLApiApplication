using CommonLibrary.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Repository.IRepository
{
    public interface ILogRepository
    {

        // Create API Access hisotry
        void LogApiItems(HttpContext httpContext, string userName, string err);

        QueryResult create_api_access_history(cp_api_access_history apiAccessHistory);

        List<cp_api_access_history> get_Api_Access_Histories();


        // Get Login Requested UserName from Middleware
        string getLogedinUserName(HttpContext httpContext);

    }
}
