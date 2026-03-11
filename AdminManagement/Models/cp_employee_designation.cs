using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_employee_designation : BaseModel
    {
        #region Fields
        private string _id;
        private string _permission_id;  // This column used for cp_user_designation
        private string _user_id;
        private string _designation_name;
        private string _short_name;
        private int    _grade;

        #endregion Fields

        #region properties
        public string id
        {
            get { return  _id; }
            set { _id = value; }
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
        public string designation_name
        {
            get { return _designation_name; }
            set { _designation_name = value; }
        }
        public string short_name
        {
            get { return _short_name; }
            set { _short_name = value; }
        }
        public int grade
        {
            get { return _grade; }
            set { _grade = value; }
        }

        #endregion properties

        public cp_employee_designation()
        {
            _id = string.Empty;
            _designation_name = string.Empty;
            _short_name = string.Empty;
            _grade =0;
            table_name = "cp_employee_designation";
            primary_table_column = "id";
        }
    }
}
