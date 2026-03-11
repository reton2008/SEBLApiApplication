using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthorizationManagement.Models
{
    public class cp_authorization_log : BaseModel
    {
        private string _module_id;
        private Guid _queue_id;
        private string _menu_id;
        private string _table_name;
        private string _table_rowid;
        private string _column_name;
        private string _data_type;
        private string _old_value;
        private string _new_value;
        private string _remarks;
        private string _action_status;
        private int    _primary_table_flag;
        private string _log_status;
        private string _reason_decline;


        public string module_id
        {
            get { return _module_id; }
            set { _module_id = value; }
        }

        public Guid queue_id
        {
            get { return _queue_id; }
            set { _queue_id = value; }
        }


        public string menu_id
        {
            get { return _menu_id; }
            set { _menu_id = value; }
        }


        public string table_name
        {
            get { return _table_name; }
            set { _table_name = value; }
        }


        public string table_rowid
        {
            get { return _table_rowid; }
            set { _table_rowid = value; }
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
        
        public string old_value
        {
            get { return _old_value; }
            set { _old_value = value; }
        }
        
        public string new_value
        {
            get { return _new_value; }
            set { _new_value = value; }
        }
        
        public string action_status
        {
            get { return _action_status; }
            set { _action_status = value; }
        }
        
        public int primary_table_flag
        {
            get { return _primary_table_flag; }
            set { _primary_table_flag = value; }
        }

        public string remarks
        {
            get { return _remarks; }
            set { _remarks = value; }
        }
        
        public string log_status
        {
            get { return _log_status; }
            set { _log_status = value; }
        }
        
        public string reason_decline
        {
            get { return _reason_decline; }
            set { _reason_decline = value; }
        }



        public cp_authorization_log() 
        {
            _module_id = string.Empty;
            _queue_id= Guid.NewGuid();
            _menu_id = string.Empty;
            _table_name = string.Empty;
            _table_rowid = string.Empty;
            _column_name = string.Empty;
            _data_type = string.Empty;
            _old_value = string.Empty;
            _new_value = string.Empty;
            _remarks = string.Empty;
            _action_status = string.Empty;
            _primary_table_flag = 0; 
            _log_status = string.Empty; 
            _reason_decline = string.Empty;
            table_name = "cp_authorization_log";
            primary_table_column = "queue_id";
        }
    }
}
