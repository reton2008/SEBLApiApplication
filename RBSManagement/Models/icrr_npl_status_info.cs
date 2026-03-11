using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class icrr_npl_status_info: BaseModel
    {
        #region Fields
        
        private string _lon_status_id;
        private string _lon_status_nm;
        #endregion
        #region properties
        public string lon_status_id
        {
            get { return _lon_status_id; }
            set { _lon_status_id = value; }
        }
        public string lon_status_nm
        {
            get { return _lon_status_nm; }
            set { _lon_status_nm = value; }
        }
        #endregion properties
        public icrr_npl_status_info()
        {
            _lon_status_id = string.Empty;
            _lon_status_nm = string.Empty;
            table_name = "COR_NPL_STATUS_CODE";
            primary_table_column = "LON_STATUS_ID";
        }

    }
}
