using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class MenuCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Icon { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public List<ReportMenuDto> Reports { get; set; } = new List<ReportMenuDto>();
        public int ReportCount => Reports?.Count ?? 0;
    }
}
