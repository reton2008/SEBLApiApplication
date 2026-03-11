using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Models
{
    public class cp_logged_user_token
    {
        #region Fields
        private string _user_name;
        private string _local_ip;
        private string _branch_id;
        private string _dept_id;
        private string _designation_id;
        private string _browser_details;
        private string _jwt_token;
        private int _token_request_no;
        private string _last_request_time;

        #endregion Fields

        #region properties
        [Required]
        public string user_name
        {
            get { return _user_name; }
            set { _user_name = value; }
        }

        [Required]
        public string local_ip
        {
            get { return _local_ip; }
            set { _local_ip = value; }
        }

        [Required]
        public string branch_id
        {
            get { return _branch_id; }
            set { _branch_id = value; }
        }

        [Required]
        public string dept_id
        {
            get { return _dept_id; }
            set { _dept_id = value; }
        }

        [Required]
        public string designation_id
        {
            get { return _designation_id; }
            set { _designation_id = value; }
        }

        [Required]
        public string browser_details
        {
            get { return _browser_details; }
            set { _browser_details = value; }
        }

        [Required]
        public string jwt_token
        {
            get { return _jwt_token; }
            set { _jwt_token = value; }
        }

        public int token_request_no
        {
            get { return _token_request_no; }
            set { _token_request_no = value; }
        }
        public string last_request_time
        {
            get { return _last_request_time; }
            set { _last_request_time = value; }
        }
        #endregion properties

        public cp_logged_user_token()
        {
            user_name = string.Empty;
            local_ip = string.Empty;
            designation_id = string.Empty;
            branch_id = string.Empty;
            dept_id = string.Empty;
            browser_details = string.Empty;
            jwt_token = string.Empty;
            token_request_no = 0;
            last_request_time = string.Empty;
        }
    }
}
