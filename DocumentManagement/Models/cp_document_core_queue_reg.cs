using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagement.Models
{
    public class cp_document_core_queue_reg : BaseModel
    {
        #region Fields

        private string _module_id;
        private string _queue_id;
        private int    _sl_no;
        private string _remarks;
        private string _file_navigate_url;
        private string _file_nm;
        private string _folder_location;
        private string _status_id;
        private string _file_guid;
        private string _ftp_flag;
        private string _encrypt_flag;

        #endregion Fields

        #region properties
        public string module_id
        {
            get { return _module_id; }
            set { _module_id = value; }
        }

        public string queue_id
        {
            get { return _queue_id; }
            set { _queue_id = value; }
        }

        public int sl_no
        {
            get { return _sl_no; }
            set { _sl_no = value; }
        }

        public string remarks
        {
            get { return _remarks; }
            set { _remarks = value; }
        }

        public string file_navigate_url
        {
            get { return _file_navigate_url; }
            set { _file_navigate_url = value; }
        }
        
        public string file_nm
        {
            get { return _file_nm; }
            set { _file_nm = value; }
        }
        
        public string folder_location
        {
            get { return _folder_location; }
            set { _folder_location = value; }
        }
        
        public string status_id
        {
            get { return _status_id; }
            set { _status_id = value; }
        }
        
        public string file_guid
        {
            get { return _file_guid; }
            set { _file_guid = value; }
        }
        public string ftp_flag
        {
            get { return _ftp_flag; }
            set { _ftp_flag = value; }
        }
        
        public string encrypt_flag
        {
            get { return _encrypt_flag; }
            set { _encrypt_flag = value; }
        }
        #endregion properties

    }
}
