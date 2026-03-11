using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_module_info : BaseModel
    {
        #region Fields
        private string _module_id;
        private string _module_name;
        private string _permission_id; // This column used for cp_module_info
        private string _user_id;
        private string _role_id;
        private string _module_short_name;
        private string _module_ui_ip;
        private string _module_api_ip;
        private string _module_nevigation_link;
        private string _module_user_id;
        private string _module_password;
        private string _module_order;
        private string _module_image;
        private string _module_color_class;
        private string _module_font_awesome;
        private string _module_i_class;
        #endregion Fields

        #region properties
        public string module_id
        {
            get { return _module_id; }
            set { _module_id = value; }
        }

        public string module_name
        {
            get { return _module_name; }
            set { _module_name = value; }
        }

        public string user_id
        {
            get { return _user_id; }
            set { _user_id = value; }
        }
        public string role_id
        {
            get { return _role_id; }
            set { _role_id = value; }
        }

        public string permission_id
        {
            get { return _permission_id; }
            set { _permission_id = value; }
        }

        public string module_short_name
        {
            get { return _module_short_name; }
            set { _module_short_name = value; }
        }

        public string module_ui_ip
        {
            get { return _module_ui_ip; }
            set { _module_ui_ip = value; }
        }
        
        public string module_api_ip
        {
            get { return _module_api_ip; }
            set { _module_api_ip = value; }
        }

        public string module_nevigation_link
        {
            get { return _module_nevigation_link; }
            set { _module_nevigation_link = value; }
        }

        public string module_user_id
        {
            get { return _module_user_id; }
            set { _module_user_id = value; }
        }

        public string module_password
        {
            get { return _module_password; }
            set { _module_password = value; }
        }
        
        public string module_order
        {
            get { return _module_order; }
            set { _module_order = value; }
        }
        
        public string module_image
        {
            get { return _module_image; }
            set { _module_image = value; }
        }

        public string module_color_class
        {
            get { return _module_color_class; }
            set { _module_color_class = value; }
        }

        public string module_font_awesome
        {
            get { return _module_font_awesome; }
            set { _module_font_awesome = value; }
        }

        public string module_i_class
        {
            get { return _module_i_class; }
            set { _module_i_class = value; }
        }


        public cp_module_info()
        {
            _module_id = string.Empty;
            _module_name = string.Empty;
            _permission_id = string.Empty;
            _user_id = string.Empty;
            _role_id = string.Empty;
            _module_short_name = string.Empty;
            _module_ui_ip = string.Empty;
            _module_api_ip = string.Empty;
            _module_nevigation_link = string.Empty;
            _module_user_id = string.Empty;
            _module_password = string.Empty;
            _module_order = string.Empty;
            _module_image = string.Empty;
            _module_color_class = string.Empty;
            _module_font_awesome = string.Empty;
            _module_i_class = string.Empty;
            table_name = "cp_module_info";
            primary_table_column = "module_id";
        }
        #endregion properties

    }
}
