using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class rbs_rpt_cntrl_item:BaseModel
    {
        #region Fields
        private int _cntrl_id;
        private string _item_value;
        private string _item_text;
        #endregion Fields

        #region properties
        public int cntrl_id
        {
            get { return _cntrl_id; }
            set { _cntrl_id = value; }
        }
        public string item_value
        {
            get { return _item_value; }
            set { _item_value = value; }
        }
        public string item_text
        {
            get { return _item_text; }
            set { _item_text = value; }
        }
        #endregion properties

        public rbs_rpt_cntrl_item()
        {
            _cntrl_id = 0;
            _item_value = string.Empty;
            _item_text = string.Empty;
            table_name = "SEBL_RPT_CNTRL_ITEM_VAL";
            
        }


    }
}
