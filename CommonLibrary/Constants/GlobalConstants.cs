using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Constants
{
    public static class GlobalConstants
    {
        // Authorized constants
        public static string c_auth_status_authorized = "A";
        public static string c_auth_status_unauthorized = "U";
        public static string c_auth_status_declined = "D";


        // Active & Unactive constants
        public static int c_status_active = 1;
        public static int c_status_unactive = 0;

        // Action Status constants
        public static int c_status_insert = 1;
        public static int c_status_update = 2;
        public static int c_status_delete = 3;

        //Currrent time 
        public static string c_current_date = DateTime.Now.ToString();

        public static string control_center_ui = "http://czbapps.citizensbankbd.com/";

        public static Array ip = new[] { "10.130.101.13", "10.130.101.14"};

    }
}
