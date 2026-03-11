using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class ReportMenuDto
    {
        public int MenuId { get; set; }
        public string MenuTitle { get; set; }
        public string NavigateUrl { get; set; }
        public string ImageUrl { get; set; }
        public string ReportName { get; set; }
        public string ReportType { get; set; }
        public string OutputFormat { get; set; }
    }
}
