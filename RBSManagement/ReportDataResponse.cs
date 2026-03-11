using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement
{
    public class ReportDataResponse
    {
        public List<Dictionary<string, object>> Data { get; set; } = new List<Dictionary<string, object>>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages
        {
            get
            {
                return PageSize > 0 ? (int)System.Math.Ceiling(TotalCount / (double)PageSize) : 0;
            }
        }
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
    }
}
