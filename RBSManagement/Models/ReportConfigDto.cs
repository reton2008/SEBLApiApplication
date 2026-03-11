using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class ReportConfigDto
    {
        public int MenuId { get; set; }
        public int ConnId { get; set; }
        public string ReportName { get; set; }
        public string ReportFileName { get; set; }
        public string StoredProcName { get; set; }
        public int CommandTimeout { get; set; } = 30;
        public string ReportType { get; set; } = "PROC";
        public string OutputFormat { get; set; } = "GRID";
        public string ChartType { get; set; }
        public bool IsCached { get; set; }
        public int? CacheDuration { get; set; }
        public decimal MaxRows { get; set; } = 10000;
        public bool IsExportable { get; set; } = true;
        public string ExportFormats { get; set; } = "PDF,EXCEL,CSV";
    }
}
