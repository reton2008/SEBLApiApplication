using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogInManagement.Model
{
    public class ADUsers
    {
        #region fields
        private string _str_sid;
        private string _str_guid;
        private string _str_user_name;
        private string _str_display_name;
        private string _str_first_name;
        private string _str_last_name;
        private string _str_full_name;
        private string _str_email;
        private string _str_login_name;
        private string _str_distinguished_name;
        private string _str_phone_number;
        private string _str_member;
        private string _str_designation;
        private string _str_department;
        #endregion fields

        #region properties
        public string SID
        {
            get { return _str_sid ; }
            set { _str_sid = value; }
        }

        public string GUID
        {
            get { return _str_guid ; }
            set { _str_guid = value; }
        }

        public string UserName
        {
            get { return _str_user_name;  }
            set { _str_user_name = value; }
        }
        public string DisplayName
        {
            get { return _str_display_name ;  }
            set { _str_display_name = value; }
        }
        public string FirstName
        {
            get { return _str_first_name; }
            set { _str_first_name = value; }
        }
        public string LastName
        {
            get { return _str_last_name; }
            set { _str_last_name = value; }
        }
        public string FullName
        {
            get { return _str_full_name; }
            set { _str_full_name = value; }
        }
        public string Email
        {
            get { return _str_email; }
            set { _str_email = value; }
        }
        public string LogInName
        {
            get { return _str_login_name; }
            set { _str_login_name = value; }
        }
        public string DistinguishedName
        {
            get { return _str_distinguished_name; }
            set { _str_distinguished_name = value; }
        }
        public string PhoneNumber
        {
            get { return _str_phone_number; }
            set { _str_phone_number = value; }
        }
        public string Member
        {
            get { return _str_member; }
            set { _str_member = value; }
        }
        public string Designation
        {
            get { return _str_designation; }
            set { _str_designation = value; }
        }
        public string Department
        {
            get { return _str_department; }
            set { _str_department = value; }
        }
        #endregion
        #region constructor
        public ADUsers()
        {
            _str_sid = string.Empty;
            _str_guid = string.Empty;
            _str_user_name = string.Empty;
            _str_display_name = string.Empty;
            _str_first_name = string.Empty;
            _str_last_name = string.Empty;
            _str_full_name = string.Empty;
            _str_email = string.Empty;
            _str_login_name = string.Empty;
            _str_distinguished_name = string.Empty;
            _str_phone_number = string.Empty;
            _str_member = string.Empty;
            _str_designation = string.Empty;
            _str_department = string.Empty;
        }
        #endregion constructor
    }
}
