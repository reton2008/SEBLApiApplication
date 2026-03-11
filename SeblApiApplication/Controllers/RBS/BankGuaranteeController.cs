using CommonLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RBSManagement.Models;
using RBSManagement.Repository.IRepository;
using System.Diagnostics.Metrics;

namespace SeblApiApplication.Controllers.RBS
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankGuaranteeController : ControllerBase
    {
        private readonly IBankGuaranteeRepository _bankGuaranteeInfo;
        QueryResult queryResult = new QueryResult();
        public BankGuaranteeController(IBankGuaranteeRepository bankGuaranteeRepository)
        {
            _bankGuaranteeInfo = bankGuaranteeRepository;
        }

        //******************************************************************************************************************
        //	                                                                                                              //
        //	                                  Bank Guarantee Creation Api                                                 //
        //	                                                                                                              //
        //******************************************************************************************************************

        /*******************************************************************************************************************/
        [HttpGet("get_branch_info")]
        public IActionResult getBranchList()
        {
            var Branch = _bankGuaranteeInfo.getBranchInfoList();
            if (Branch == null)
                return NotFound("Data not found.");

            var response = Branch.Select(x => new
            {
                name = x.branch_name,
                code = x.branch_id,
                service_type = x.service_type_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_customer_info")]
        public IActionResult getCustomerInfoList()
        {
            var Customer = _bankGuaranteeInfo.getCustomerInfoList();
            if (Customer == null)

                return NotFound("Data not found.");

            var response = Customer.Select(x => new
            {
                name = x.customer_name,
                code = x.customer_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_customer_by_id")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult getCustomerByID(string id)
        {
            var Customer = _bankGuaranteeInfo.getCustomerByID(id);
            if (Customer == null)
                return NotFound("Data not found.");

            return Ok(Customer);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_customer_group_info")]
        public IActionResult getCustomerGroupInfoList()
        {
            var CustomerGroup = _bankGuaranteeInfo.getCustomerGroupInfoList();
            if (CustomerGroup == null)
                return NotFound("Data not found.");


            var response = CustomerGroup.Select(x => new
            {
                name = x.group_name,
                code = x.group_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_customer_group_by_id")]
        //[Authorize(Policy = "UserAccess")]
        public IActionResult getCustomerGroupByID(string id)
        {
            var Customer = _bankGuaranteeInfo.getCustomerGroupByID(id);
            if (Customer == null)
                return NotFound("Data not found.");

            return Ok(Customer);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_customer_country_info")]
        public IActionResult getCustomerCountryInfoList()
        {
            var Country = _bankGuaranteeInfo.getCustomerCountryInfoList();
            if (Country == null)
                return NotFound("Data not found.");

            var response = Country.Select(x => new
            {
                name = x.country_name,
                code = x.country_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_guarantee_prd_info")]
        public IActionResult getGuaranteePrdInfoList()
        {
            var Guarantee_Prd = _bankGuaranteeInfo.getGuaranteePrdInfoList();
            if (Guarantee_Prd == null)
                return NotFound("Data not found.");

            var response = Guarantee_Prd.Select(x => new
            {
                name = x.gur_prd_name,
                code = x.gur_prd_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/

        [HttpGet("get_guarantee_prd_info_by_serviceType")]
        public IActionResult GetGuaranteePrdTypeInfoListByServiceType([FromQuery] string serviceType)
        {
            var guaranteePrdTypeList = _bankGuaranteeInfo.GetGuaranteePrdTypeInfoListByServiceType(serviceType);

            if (guaranteePrdTypeList == null || !guaranteePrdTypeList.Any())
                return NotFound("No data found for the selected service type.");

            var response = guaranteePrdTypeList.Select(x => new
            {
                name = x.gur_prd_name,
                code = x.gur_prd_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_guarantee_prd_type_info")]
        public IActionResult getGuaranteePrdTypeInfoList()
        {
            var Guarantee_Prd_Type = _bankGuaranteeInfo.getGuaranteeTypeInfoList();
            if (Guarantee_Prd_Type == null)
                return NotFound("Data not found.");

            var response = Guarantee_Prd_Type.Select(x => new
            {
                name = x.gur_type_name,
                code = x.gur_type_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_guarantee_type_by_prd_id")]
        public IActionResult getGuaranteePrdTypeInfoListByProductId([FromQuery] string prd_id)
        {
            var Guarantee_Prd_Type = _bankGuaranteeInfo.getGuaranteePrdTypeInfoListByProductId(prd_id);
            if (Guarantee_Prd_Type == null)
                return NotFound("Data not found.");

            var response = Guarantee_Prd_Type.Select(x => new
            {
                name = x.gur_type_name,
                code = x.gur_type_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_currency_info")]
        public IActionResult getCurrencyInfoList()
        {
            var Currency = _bankGuaranteeInfo.getCurrencyInfoList();
            if (Currency == null)
                return NotFound("Data not found.");

            var response = Currency.Select(x => new
            {
                name = x.currency_name,
                code = x.currency_id
            });

            return Ok(response);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        [HttpGet("get_bank_guarantee_dataList")]
        //[Authorize(Policy = "UserAccess")]
        //[EnableRateLimiting("fixed")]
        public IActionResult getBankGuaranteeDataList()
        {
            var Branch = _bankGuaranteeInfo.getBankGuaranteeDataList();
            if (Branch == null)
                return NotFound("Data not found.");

            return Ok(Branch);
        }
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/
        //[HttpGet("get_bank_guarantee_info")]
        ////[Authorize(Policy = "UserAccess")]
        ////[EnableRateLimiting("fixed")]
        //public IActionResult getBankGuaranteeInfo()
        //{
        //    var Branch = _bankGuaranteeInfo.getBankGuaranteeInfo();
        //    if (Branch == null)
        //        return NotFound("Data not found.");

        //    return Ok(Branch);
        //}
        /*******************************************************************************************************************/

        /*******************************************************************************************************************/

        [HttpPost("create_bankGuarantee")]
        // [Authorize(Roles = "Admin")] 
        public IActionResult createBankGuarantee(bankGuarantee_info cpBankGuarantee)
        {
            try
            {
                var result = _bankGuaranteeInfo.createUpdateBankGuarantee(cpBankGuarantee);

                if (result.status_code == "S")
                {
                    return Ok(new
                    {
                        status_code = "S",
                        message = "Bank Guarantee saved successfully.",
                        result_id = result.result_id
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        status_code = "E",
                        message = result.error_msg
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status_code = "E",
                    message = ex.Message
                });
            }
        }
        /*******************************************************************************************************************/

        /********************************************************************************************************************/
        [HttpPut("update_bankGuarantee")]
        public IActionResult UpdateBankGuarantee(bankGuarantee_info model)
        {
            var result = _bankGuaranteeInfo.UpdateBankGuarantee(model);

            if (result.status_code == "S")
                return Ok(result);

            return BadRequest(result);
        }

        /********************************************************************************************************************/

        /********************************************************************************************************************/
        [HttpDelete("delete_bankGuarantee/{id}")]
        public IActionResult DeleteBankGuarantee(decimal id)
        {
            var result = _bankGuaranteeInfo.DeleteBankGuarantee(id);
            return Ok(result);
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        [HttpGet("is_manual_entry_needed")]
        public async Task<IActionResult> GetManualEntryStatus()
        {
            int result = await _bankGuaranteeInfo.IsManualEntryNeeded();
            return Ok(result); // Returns integer 0 or 1
        }
        /********************************************************************************************************************/
    }
}
