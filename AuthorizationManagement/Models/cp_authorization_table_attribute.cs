using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthorizationManagement.Models
{
    public class cp_authorization_table_attribute 
    {
        private string _table_name;
        private string _column_name;
        private string _data_type;
        private string _value;
        private string _old_value;

        public string table_name
        {
            get { return _table_name; }
            set { _table_name = value; }
        }
        
        public string column_name
        {
            get { return _column_name; }
            set { _column_name = value; }
        }
        
        public string data_type
        {
            get { return _data_type; }
            set { _data_type = value; }
        }
        
        public string value
        {
            get { return _value; }
            set { _value = value; }
        }
        
        public string old_value
        {
            get { return _old_value; }
            set { _old_value = value; }
        }
        

        public cp_authorization_table_attribute() 
        {
            _table_name = string.Empty;
            _column_name = string.Empty;
            _data_type = string.Empty;
            _value = string.Empty;
            _old_value = string.Empty;
        }
    }
}
