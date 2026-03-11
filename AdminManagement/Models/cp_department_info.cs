using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_department_info :BaseModel
    {

        #region Fields
        private string _id;
        private string _permission_id; // This column used for cp_user_department
        private string _user_id;
        private string _department_name;
        private string _short_name;
        private string _email;

        #endregion Fields

        #region properties
        public string id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string permission_id
        {
            get { return _permission_id; }
            set { _permission_id = value; }
        }
        public string department_name
        {
            get { return _department_name; }
            set { _department_name = value; }
        }
        public string user_id
        {
            get { return _user_id; }
            set { _user_id = value; }
        }
        public string short_name
        {
            get { return _short_name; }
            set { _short_name = value; }
        }
        public string email
        {
            get { return _email; }
            set { _email = value; }
        }
        
        #endregion properties

        public cp_department_info()
        {
            _id = string.Empty;
            _department_name = string.Empty;
            _short_name = string.Empty;
            _email=string.Empty;
            table_name = "cp_department_info";
            primary_table_column = "id";
        }
    }
}

