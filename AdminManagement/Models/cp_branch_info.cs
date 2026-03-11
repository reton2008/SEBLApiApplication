using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_branch_info : BaseModel
    {
        #region Fields
        private string _branch_id;
        private string _permission_id; // This column used for cp_branch_users
        private string _user_id;
        private string _branch_name;
        private string _branch_short_name;
        private string _branch_open_date;
        private int    _branch_closed_flag;
        private string _branch_closed_date;
        private string _address1;
        private string _address2;
        private string _thana_id;
        private string _city_id;
        private string _district_id;
        private string _state_id;
        private string _country_id;
        private string _zip_code;
        private string _mobile_no;
        private string _phone_no;
        private string _fax;
        private string _email;

        #endregion Fields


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
        public string permission_id
        {
            get { return _permission_id; }
            set { _permission_id = value; }
        }

        public string user_id
        {
            get { return _user_id; }
            set { _user_id = value; }
        }
        public string branch_short_name
        {
            get { return _branch_short_name; }
            set { _branch_short_name = value; }
        }

        public string branch_open_date
        {
            get { return _branch_open_date; }
            set { _branch_open_date = value; }
        }

        public int branch_closed_flag
        {
            get { return _branch_closed_flag; }
            set { _branch_closed_flag = value; }
        }

        public string branch_closed_date
        {
            get { return _branch_closed_date; }
            set { _branch_closed_date = value; }
        }

        public string address1
        {
            get { return _address1; }
            set { _address1 = value; }
        }

        public string address2
        {
            get { return _address2; }
            set { _address2 = value; }
        }

        public string thana_id
        {
            get { return _thana_id; }
            set { _thana_id = value; }
        }

        public string city_id
        {
            get { return _city_id; }
            set { _city_id = value; }
        }

        public string district_id
        {
            get { return _district_id; }
            set { _district_id = value; }
        }

        public string state_id
        {
            get { return _state_id; }
            set { _state_id = value; }
        }

        public string country_id
        {
            get { return _country_id; }
            set { _country_id = value; }
        }

        public string zip_code
        {
            get { return _zip_code; }
            set { _zip_code = value; }
        }

        public string mobile_no
        {
            get { return _mobile_no; }
            set { _mobile_no = value; }
        }

        public string phone_no
        {
            get { return _phone_no; }
            set { _phone_no = value; }
        }

        public string fax
        {
            get { return _fax; }
            set { _fax = value; }
        }

        public string email
        {
            get { return _email; }
            set { _email = value; }
        }

        
        #endregion properties

        public cp_branch_info()
        {
            _branch_id = string.Empty;
            _branch_name = string.Empty;
            _branch_short_name = string.Empty;
            _branch_open_date = string.Empty;
            _branch_closed_flag = 0;
            _branch_closed_date = string.Empty;    
            _address1 = string.Empty;
            _address2 = string.Empty;
            _thana_id = string.Empty; 
            _city_id = string.Empty;
            _district_id = string.Empty;
            _state_id = string.Empty;
            _country_id = string.Empty;
            _zip_code = string.Empty;
            _mobile_no = string.Empty;
            _phone_no = string.Empty;
            _fax = string.Empty;
            table_name = "cp_branch_info";
            primary_table_column = "branch_id";
        }
    }
}
