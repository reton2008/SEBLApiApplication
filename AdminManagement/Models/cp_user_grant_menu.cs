using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_user_grant_menu : BaseModel
    {
        #region Fields

        private string _grant_id;

        private string _grant_type;

        private string _user_id; 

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

        public string user_id
        { 
            get { return _user_id; }
            set { _user_id = value; }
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


        public cp_user_grant_menu()
        {
            _grant_id = string.Empty;
            _grant_type = string.Empty;
            _user_id = string.Empty;
            _menu_id = string.Empty;
            _active = 0;
            table_name = "cp_user_grant_menu";
            primary_table_column = "grant_id";
        }
    }
}
