using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class ExecuteReportRequest
    {
        public int MenuId { get; set; }
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 100;
        public string? SortColumn { get; set; } 
        public string SortDirection { get; set; } = "ASC";
    }

    // Add new class for parameter serialization
    public class ReportParameterValue
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string DataType { get; set; }
    }
}
