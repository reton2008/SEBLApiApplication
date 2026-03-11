using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_customer_info:BaseModel
    {
        #region Fields
        private string _customer_id;
        private string _customer_name;
        #endregion

        #region properties
        public string customer_id
        {
            get { return _customer_id; }
            set { _customer_id = value; }
        }
        public string customer_name
        {
            get { return _customer_name; }
            set { _customer_name = value; }
        }
        #endregion properties
        public bg_customer_info()
        {
            _customer_id = string.Empty;
            _customer_name = string.Empty;
            table_name = "COR_CUS_PROFILE";
            primary_table_column = "CUSTOMER_ID";
        }
    }
}
