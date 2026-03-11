using CommonLibrary.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Models
{
    public class cp_menu_master : BaseModel
    {
        #region Fields
        private string _menu_id;
        private string _menu_title;
        private string _parent_menu_id; 
        private string _parent_menu_name; 
        private string _navigate_url;
        private string _menu_icon;
        private string _menu_image_url;
        private int _menu_order;
        private string _module_id;
        private string _module_name;
        #endregion Fields


        #region properties
        public string menu_id
        {
            get { return _menu_id; }
            set { _menu_id = value; }
        }
        
        public string menu_title
        {
            get { return _menu_title; }
            set { _menu_title = value; }
        }
        
        public string parent_menu_id
        {
            get { return _parent_menu_id; }
            set { _parent_menu_id = value; }
        }
        
        public string navigate_url
        {
            get { return _navigate_url; }
            set { _navigate_url = value; }
        }
        
        public string menu_icon
        {
            get { return _menu_icon; }
            set { _menu_icon = value; }
        }
        
        public string menu_image_url
        {
            get { return _menu_image_url; }
            set { _menu_image_url = value; }
        }
        
        public int menu_order
        {
            get { return _menu_order; }
            set { _menu_order = value; }
        }
        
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
        public string parent_menu_name
        {
            get { return _parent_menu_name; }
            set { _parent_menu_name = value; }
        }

        #endregion properties
    }
}
