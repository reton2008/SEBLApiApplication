using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_document_upload_config : BaseModel
    {
        #region Fields
        private string _module_id;
        private string _ftp_location;  // this column used for cp_user_designation
        private string _ftp_folder_nm;
        private string _save_filepath;
        private string _ftp_user_nm;
        private string _ftp_password;
        private string _encrypt_flag;
        private string _local_decrypt_filepath;
        private string _local_filepath;
        private string _ftp_flag;

        #endregion Fields

        #region properties
        public string module_id
        {
            get { return _module_id; }
            set { _module_id = value; }
        }

        public string ftp_location
        {
            get { return _ftp_location; }
            set { _ftp_location = value; }
        }

        public string ftp_folder_nm
        {
            get { return _ftp_folder_nm; }
            set { _ftp_folder_nm = value; }
        }

        public string save_filepath
        {
            get { return _save_filepath; }
            set { _save_filepath = value; }
        }

        public string ftp_user_nm
        {
            get { return _ftp_user_nm; }
            set { _ftp_user_nm = value; }
        }
        
        public string ftp_password
        {
            get { return _ftp_password; }
            set { _ftp_password = value; }
        }

        public string encrypt_flag
        {
            get { return _encrypt_flag; }
            set { _encrypt_flag = value; }
        }

        public string local_decrypt_filepath
        {
            get { return _local_decrypt_filepath; }
            set { _local_decrypt_filepath = value; }
        }
        
        public string local_filepath
        {
            get { return _local_filepath; }
            set { _local_filepath = value; }
        }
        
        public string ftp_flag
        {
            get { return _ftp_flag; }
            set { _ftp_flag = value; }
        }

        #endregion properties
    }
}
