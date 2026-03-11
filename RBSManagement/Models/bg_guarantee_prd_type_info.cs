using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_guarantee_prd_type_info : BaseModel
    {

        #region Fields
        private string _gur_type_id;
        private string _gur_type_name;
        #endregion
        #region properties
        public string gur_type_id
        {
            get { return _gur_type_id; }
            set { _gur_type_id = value; }
        }
        public string gur_type_name
        {
            get { return _gur_type_name; }
            set { _gur_type_name = value; }
        }
        #endregion properties
        public bg_guarantee_prd_type_info()
        {
            _gur_type_id = string.Empty;
            _gur_type_name = string.Empty;
            table_name = "CRP_GUARANTEE_TYPE";
            primary_table_column = "GUR_TYPE_ID";
        }
    }
}
