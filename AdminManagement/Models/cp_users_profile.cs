using AdminManagement.Models;
using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Models 
{
    public class cp_users_profile : BaseModel
    {
        #region Fields

        private string _user_id { get; set; }
        private string _user_name { get; set; }
        private string _first_name { get; set; }
        private string _last_name { get; set; }
        private string _full_name { get; set; }
        private string _permanent_address { get; set; }
        private string _present_address { get; set; }
        private string _phone_number { get; set; }
        private string _fathers_name { get; set; }
        private string _mothers_name { get; set; }
        private string _spouse_name { get; set; }
        private string _emergency_contact_number { get; set; }
        private string _blood_group { get; set; }
        private string _nid { get; set; }
        private string _email { get; set; }
        private string _employee_id { get; set; }
        private string _lock_ends { get; set; }
        private int _locked { get; set; }
        private List<cp_department_info> _cp_department_Info;

        private List<cp_employee_designation> _cp_employee_designation;

        #endregion

        #region properties
        public string user_id
        {
            get { return _user_id; }
            set { _user_id = value; }
        }

        public string user_name
        {
            get { return _user_name; }
            set { _user_name = value; }
        }
        public string first_name
        {
            get { return _first_name; }
            set { _first_name = value; }
        }
        public string last_name
        {
            get { return _last_name; }
            set { _last_name = value; }
        }
        public string full_name
        {
            get { return _full_name; }
            set { _full_name = value; }
        }
        public string permanent_address
        {
            get { return _permanent_address; }
            set { _permanent_address = value; }
        }

        public string present_address
        {
            get { return _present_address; }
            set { _present_address = value; }
        }

        public string phone_number
        {
            get { return _phone_number; }
            set { _phone_number = value; }
        }

        public string fathers_name
        {
            get { return _fathers_name; }
            set { _fathers_name = value; }
        }

        public string mothers_name
        {
            get { return _mothers_name; }
            set { _mothers_name = value; }
        }

        public string spouse_name
        {
            get { return _spouse_name; }
            set { _spouse_name = value; }
        }

        public string emergency_contact_number
        {
            get { return _emergency_contact_number; }
            set { _emergency_contact_number = value; }
        }

        public string blood_group
        {
            get { return _blood_group; }
            set { _blood_group = value; }
        }
        
        public string nid
        {
            get { return _nid; }
            set { _nid = value; }
        }
        
        public string email
        {
            get { return _email; }
            set { _email = value; }
        }
        
        public string employee_id
        {
            get { return _employee_id; }
            set { _employee_id = value; }
        }
        public string lock_ends
        {
            get { return _lock_ends; }
            set { _lock_ends = value; }
        }
        public int locked
        {
            get { return _locked; }
            set { _locked = value; }
        }
        public List<cp_department_info> department_onfo
        {
            get { return _cp_department_Info; }
            set { _cp_department_Info = value; }
        }
        public List<cp_employee_designation> employee_designation
        {
            get { return _cp_employee_designation; }
            set { _cp_employee_designation = value; }
        }
        #endregion
    }
}
