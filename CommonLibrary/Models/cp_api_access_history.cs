using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Models
{
    public class cp_api_access_history
    {
        #region Fields
        private string _id;
        private string _user_name;
        private string _module_id;
        private string _machine_id;
        private string _local_ip;
        private string _local_port;
        private string _remote_ip;
        private string _remote_port;
        private string _browser_details;
        private string _query_string;
        private string _path_base;
        private string _path;
        private string _method;
        private string _host;
        private string _status_code;
        private string _status_message;
        private string _make_dt;
        //public string _id;
        #endregion Fields

        #region properties
        public string id
        {
            get { return _id; }
            set { _id = value; }
        }
        
        public string user_name
        {
            get { return _user_name; }
            set { _user_name = value; }
        }
        
        public string module_id
        {
            get { return _module_id; }
            set { _module_id = value; }
        }
        
        public string machine_id
        {
            get { return _machine_id; }
            set { _machine_id = value; }
        }
        
        public string local_ip
        {
            get { return _local_ip; }
            set { _local_ip = value; }
        }
        
        public string local_port
        {
            get { return _local_port; }
            set { _local_port = value; }
        }

        public string remote_ip
        {
            get { return _remote_ip; }
            set { _remote_ip = value; }
        }
        
        public string remote_port
        {
            get { return _remote_port; }
            set { _remote_port = value; }
        }
        
        public string browser_details
        {
            get { return _browser_details; }
            set { _browser_details = value; }
        }
        
        public string query_string
        {
            get { return _query_string; }
            set { _query_string = value; }
        }

        public string path_base
        {
            get { return _path_base; }
            set { _path_base = value; }
        }
        
        public string path
        {
            get { return _path; }
            set { _path = value; }
        }
        
        public string method
        {
            get { return _method; }
            set { _method = value; }
        } 
        
        public string host
        {
            get { return _host; }
            set { _host = value; }
        }
        
        public string status_code
        {
            get { return _status_code; }
            set { _status_code = value; }
        }
        
        public string status_message
        {
            get { return _status_message; }
            set { _status_message = value; }
        }
        
        public string make_dt
        {
            get { return _make_dt; }
            set { _make_dt = value; }
        }

        #endregion Properties
    }
}
