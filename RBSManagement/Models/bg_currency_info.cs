using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class bg_currency_info:BaseModel
    {
        #region Fields
        private string _currency_id;
        private string _currency_name;
        #endregion
        #region properties
        public string currency_id
        {
            get { return _currency_id; }
            set { _currency_id = value; }
        }
        public string currency_name
        {
            get { return _currency_name; }
            set { _currency_name = value; }
        }
        #endregion properties
        public bg_currency_info()
        {
            _currency_id = string.Empty;
            _currency_name = string.Empty;
            table_name = "CURRENCY";
            primary_table_column = "CURRENCY_ID";
        }
    }
}
