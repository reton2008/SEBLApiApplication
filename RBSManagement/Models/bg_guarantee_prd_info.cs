using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_guarantee_prd_info:BaseModel
    {
        #region Fields
        private string _gur_prd_id;
        private string _gur_prd_name;
        #endregion
        #region properties
        public string gur_prd_id
        {
            get { return _gur_prd_id; }
            set { _gur_prd_id = value; }
        }
        public string gur_prd_name
        {
            get { return _gur_prd_name; }
            set { _gur_prd_name = value; }
        }
        #endregion properties
        public bg_guarantee_prd_info()
        {
            _gur_prd_id = string.Empty;
            _gur_prd_name = string.Empty;
            table_name = "CRP_GUARANTEE_PRD";
            primary_table_column = "GUR_PRD_ID";
        }
    }
}
