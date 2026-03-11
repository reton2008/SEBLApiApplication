using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class ControlItemDto
    {
        public string ItemValue { get; set; }
        public string ItemText { get; set; }
        public bool EnableFlag { get; set; } = true;
        public int ReportOrder { get; set; }
    }
}
