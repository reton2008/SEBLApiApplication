using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class ReportParameterDto
    {
        public int MenuId { get; set; }
        public int SlNo { get; set; }
        public string ParameterName { get; set; }
        public string ParameterCaption { get; set; }
        public string ParameterDataType { get; set; }
        public int ParameterMaxLength { get; set; }
        public string DefaultValue { get; set; }
        public string ParameterUserAsist { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsReadonly { get; set; }
        public bool IsVisible { get; set; } = true;
        public string ControlType { get; set; }
        public decimal? ControlId { get; set; }
        public int? ParamDependency { get; set; }
        public string ValidationRegex { get; set; }
        public string DependsOn { get; set; }
        public string ControlName { get; set; }
        public string StoredProcName { get; set; }
        public string DataValueField { get; set; }
        public string DataTextField { get; set; }
        public List<ControlItemDto> ControlItems { get; set; } = new List<ControlItemDto>();
    }
}
