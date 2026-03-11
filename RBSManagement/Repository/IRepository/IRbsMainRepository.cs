using CommonLibrary.Models;
using RBSManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository.IRepository
{
    public interface IRbsMainRepository
    {
        List<rbs_rpt_cntrl_item> getRbsRptCntrlItem();
        List<rbs_rpt_cntrl_item> getRptRbsTemplate();
        List<get_rbs_cb_report_info> getRbsCbReportDataList(string transDate, int templateId, int sheetId);
        QueryResult UpdateRbsValue(int fieldId, string transDate, decimal amount, string? explanation);
        List<rbs_rpt_cntrl_item> getRbsSheetByTemplateId(string template_id);
    }
}
