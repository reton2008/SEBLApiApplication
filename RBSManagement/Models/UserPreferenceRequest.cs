using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class UserPreferenceRequest
    {
        public string ColumnOrder { get; set; }
        public string ColumnWidths { get; set; }
        public string Filters { get; set; }
        public int PageSize { get; set; }
    }
}
