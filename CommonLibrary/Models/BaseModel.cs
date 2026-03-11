using CommonLibrary.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Models
{
    public class BaseModel
    {
        #region Fields
        private string _last_action;
        private string _auth_status_id;
        private string _make_by;
        private string _make_dt;
        private string _auth_1st_by;
        private string _auth_1st_dt;
        private string _auth_2nd_by;
        private string _auth_2nd_dt;
        private string _table_name;
        private string  _queue_id;
        private string _primary_table_column;
        #endregion Fields

        #region properties

        public string last_action
        {
            get { return _last_action; }
            set { _last_action = value; }
        }
        public string auth_status_id
        {
            get { return _auth_status_id; }
            set { _auth_status_id = value; }
        }
        public string auth_1st_by
        {
            get { return _auth_1st_by; }
            set { _auth_1st_by = value; }
        }
        public string auth_1st_dt
        {
            get { return _auth_1st_dt; }
            set { _auth_1st_dt = value; }
        }
        public string make_by
        {
            get { return _make_by; }
            set { _make_by = value; }
        }
        public string make_dt
        {
            get { return _make_dt; }
            set { _make_dt = value; }
        }
        public string auth_2nd_by
        {
            get { return _auth_2nd_by; }
            set { _auth_2nd_by = value; }
        }
        public string auth_2nd_dt
        {
            get { return _auth_2nd_dt; }
            set { _auth_2nd_dt = value; }
        }
        public string table_name
        {
            get { return _table_name; }
            set { _table_name = value; }
        }

        public string primary_table_column
        {
            get { return _primary_table_column; }
            set { _primary_table_column = value; }
        }
        
        public string queue_id
        {
            get { return _queue_id; }
            set { _queue_id = value; }
        }
        #endregion properties


        public BaseModel()
        {
            _auth_status_id = string.Empty;
            _make_by = string.Empty;
            _make_dt = string.Empty;
            _auth_1st_by = string.Empty;
            _auth_1st_dt = string.Empty;
            _auth_2nd_by = string.Empty;
            _auth_2nd_dt = string.Empty;
            _queue_id = string.Empty;
        }
    }
}
