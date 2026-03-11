using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_application_roles : BaseModel
    {
        #region Fields
        private string _role_id;
        private string _module_id;
        private string _module_name;
        private string _role_name;
        private string _api_access_role;

        #endregion Fields

        #region properties

        public string role_id
        {
            get { return _role_id; }
            set { _role_id = value; }
        }

        [Required]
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

        [Required]
        public string role_name
        {
            get { return _role_name; }
            set { _role_name = value; }
        }
        public string api_access_role
        {
            get { return _api_access_role; }
            set { _api_access_role = value; }
        }
        #endregion properties

        public cp_application_roles()
        {
            _role_id = string.Empty;
            _module_id = string.Empty;
            _module_id = string.Empty;
            _role_name = string.Empty;
        }
    }
}
