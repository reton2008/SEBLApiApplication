using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_sec_user_info : BaseModel
    {
        #region Fields
        private string _sec_user_id;
        private string _sec_user_name;
        #endregion
        #region properties
        public string sec_user_id
        {
            get { return _sec_user_id; }
            set { _sec_user_id = value; }
        }
        public string sec_user_name
        {
            get { return _sec_user_name; }
            set { _sec_user_name = value; }
        }
        #endregion properties
        public bg_sec_user_info()
        {
            _sec_user_id = string.Empty;
            _sec_user_name = string.Empty;
            table_name = "SEC_USER_PROFILE";
            primary_table_column = "USER_ID";
        }
    }
}
