using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_role_grant_menu : BaseModel
    {
        #region Fields

        private string _grant_id;

        private string _grant_type;

        private string _role_id; 

        private string _module_id; 

        private string _menu_id;

        private int _active;

        #endregion Fields


        #region properties

        public string grant_id
        {
            get { return _grant_id; }
            set { _grant_id = value; }
        }

        public string grant_type
        {
            get { return _grant_type; }
            set { _grant_type = value; }
        }

        public string role_id
        { 
            get { return _role_id; }
            set { _role_id = value; }
        }

        public string module_id
        {
            get { return _module_id; }
            set { _module_id = value; }
        }

        public string menu_id
        {
            get { return _menu_id; }
            set { _menu_id = value; }
        }

        public int active
        {
            get { return _active; }
            set { _active = value; }
        }
        #endregion Properties


        public cp_role_grant_menu()
        {
            _grant_id  = string.Empty;
            _grant_type= string.Empty;
            _role_id   = string.Empty;
            _module_id = string.Empty;
            _menu_id   = string.Empty;
            _active    = 0;
            table_name = "cp_role_grant_menu";
            primary_table_column = "grant_id";
        }
    }
}
