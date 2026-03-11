using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RBSManagement.Models;
using RBSManagement.Repository.IRepository;

namespace SeblApiApplication.Controllers.RBS
{
    [Route("api/[controller]")]
    [ApiController]
    public class RbsMainController : ControllerBase
    {
        private readonly IRbsMainRepository _rbsMainRepository;
        public RbsMainController(IRbsMainRepository rbsMainRepository)
        {
            _rbsMainRepository = rbsMainRepository;
        }
        //******************************************************************************************************************
        //	                                                                                                              //
        //	                                  RBS Main Creation Api                                                       //
        //	                                                                                                              //
        //******************************************************************************************************************

        /*******************************************************************************************************************/
        [HttpGet("get_rpt_rbs_sheet")]
        public IActionResult getRbsRptCntrlItem()
        {
            var Branch = _rbsMainRepository.getRbsRptCntrlItem();
            if (Branch == null)
                return NotFound("Data not found.");

            var response = Branch.Select(x => new
            {
                name = x.item_text,
                code = x.item_value
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_rpt_rbs_template")]
        public IActionResult getRptRbsTemplate()
        {
            var Branch = _rbsMainRepository.getRptRbsTemplate();
            if (Branch == null)
                return NotFound("Data not found.");

            var response = Branch.Select(x => new
            {
                name = x.item_text,
                code = x.item_value
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_rbs_cb_report_datalist")]
        //[Authorize(Policy = "UserAccess")]
        //[EnableRateLimiting("fixed")]
        public IActionResult getRbsCbReportDataList(string transDate, int templateId, int sheetId)
        {
            var Branch = _rbsMainRepository.getRbsCbReportDataList(transDate, templateId, sheetId);
            if (Branch == null)
                return NotFound("Data not found.");

            return Ok(Branch);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpPut("update_rbs_value")]
        public IActionResult UpdateRbsValue(int fieldId, string transDate, decimal amount, string? explanation)
        {
            var result = _rbsMainRepository.UpdateRbsValue(fieldId, transDate, amount, explanation);

            if (result.status_code == "S")
                return Ok(result);

            return BadRequest(result);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_rbs_sheet_by_template_id")]
        public IActionResult getRbsSheetByTemplateId([FromQuery] string template_id)
        {
            var Guarantee_Prd_Type = _rbsMainRepository.getRbsSheetByTemplateId(template_id);
            if (Guarantee_Prd_Type == null)
                return NotFound("Data not found.");

            var response = Guarantee_Prd_Type.Select(x => new
            {
                name = x.item_text,
                code = x.item_value
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/
    }
}
