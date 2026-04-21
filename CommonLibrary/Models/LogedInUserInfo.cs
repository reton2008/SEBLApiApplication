using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Models
{
    public class LogedInUserInfo
    {
        public string _user_id { get; set; }
        public string _user_name { get; set; }
        public string _email { get; set; }
        public string _first_name { get; set; }
        public string _last_name { get; set; }
        public string _role { get; set; }
        public string _cbs_user_id { get; set; }

        public string _branch_id { get; set; }
        public string _dept_id { get; set; }

    }
}
