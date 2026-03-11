using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_customer_group_info:BaseModel
    {
        #region Fields
        private string _group_id;
        private string _group_name;
        #endregion

        #region properties
        public string group_id
        {
            get { return _group_id; }
            set { _group_id = value; }
        }
        public string group_name
        {
            get { return _group_name; }
            set { _group_name = value; }
        }
        #endregion properties

        public bg_customer_group_info()
        {
            _group_id = string.Empty;
            _group_name = string.Empty;
            table_name = "COR_CUS_GROUP_PROFILE";
            primary_table_column = "GROUP_ID";
        }
    }
}
