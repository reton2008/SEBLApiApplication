using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class MenuDto
    {
        public int MenuId { get; set; }
        public string MenuTitle { get; set; }
        public int ParentMenuId { get; set; }
        public string NavigateUrl { get; set; }
        public string ImageUrl { get; set; }
        public int ReportOrder { get; set; }
        public int ModuleId { get; set; }
        public string MenuType { get; set; }
        public bool IsActive { get; set; }
        public int ChildCount { get; set; }
        public bool HasReport { get; set; }
        public List<MenuDto> Children { get; set; } = new List<MenuDto>();
    }
}
