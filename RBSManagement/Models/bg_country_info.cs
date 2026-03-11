using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_country_info : BaseModel
    {
        #region Fields
        private string _country_id;
        private string _country_name;
        #endregion
        #region properties
        public string country_id
        {
            get { return _country_id; }
            set { _country_id = value; }
        }
        public string country_name
        {
            get { return _country_name; }
            set { _country_name = value; }
        }
        #endregion properties
        public bg_country_info()
        {
            _country_id = string.Empty;
            _country_name = string.Empty;
            table_name = "COUNTRY";
            primary_table_column = "COUNTRY_ID";
        }
    }
}
