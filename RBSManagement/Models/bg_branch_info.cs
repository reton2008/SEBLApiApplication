using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_branch_info : BaseModel
    {
        #region Fields
        private string _branch_id;
        private string _branch_name;
        private string _service_type_id;
        #endregion

        #region properties
        public string branch_id
        {
            get { return _branch_id; }
            set { _branch_id = value; }
        }
        public string branch_name
        {
            get { return _branch_name; }
            set { _branch_name = value; }
        }
        public string service_type_id
        {
            get { return _service_type_id; }
            set { _service_type_id = value; }
        }
        #endregion properties

        public bg_branch_info()
        {
            _branch_id = string.Empty;
            _branch_name = string.Empty;
            _service_type_id = string.Empty;

            table_name = "BRANCH_HOME_BANK";
            primary_table_column = "branch_id";

        }
    }
}
