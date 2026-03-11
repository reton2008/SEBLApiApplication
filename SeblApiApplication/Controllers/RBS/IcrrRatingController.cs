using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RBSManagement.Models;
using RBSManagement.Repository.IRepository;

namespace SeblApiApplication.Controllers.RBS
{
    [Route("api/[controller]")]
    [ApiController]
    public class IcrrRatingController : ControllerBase
    {
        private readonly IIcrrRatingRepository _icrrRatingRepository;
        public IcrrRatingController(IIcrrRatingRepository icrrRatingRepository)
        {
            _icrrRatingRepository = icrrRatingRepository;
        }

        //******************************************************************************************************************
        //	                                                                                                              //
        //	                                  ICRR Rating Creation Api                                                    //
        //	                                                                                                              //
        //******************************************************************************************************************


        /********************************************************************************************************************/
        [HttpGet("get_npl_status_info")]
        public IActionResult getNplStatusInfoList()
        {
            var Customer = _icrrRatingRepository.getNplStatusInfoList();
            if (Customer == null)

                return NotFound("Data not found.");

            var response = Customer.Select(x => new
            {
                name = x.lon_status_nm,
                code = x.lon_status_id
            });

            return Ok(response);
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        [HttpPost("create_icrr_rating")]
        // [Authorize(Roles = "Admin")] 
        public IActionResult createIcrrRating(icrr_rating_info icrrRatingInfo)
        {
            try
            {
                var result = _icrrRatingRepository.createIcrrRating(icrrRatingInfo);

                if (result.status_code == "S")
                {
                    return Ok(new
                    {
                        status_code = "S",
                        message = "Icrr Rating Info saved successfully.",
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
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        [HttpGet("get_icrr_rating_info")]
        //[Authorize(Policy = "UserAccess")]
        //[EnableRateLimiting("fixed")]
        public IActionResult getIcrrRatingInfo()
        {
            var Branch = _icrrRatingRepository.getIcrrRatingInfo();
            if (Branch == null)
                return NotFound("Data not found.");

            return Ok(Branch);
        }
        /********************************************************************************************************************/

        /********************************************************************************************************************/
        [HttpPut("update_icrr_rating")]
        public IActionResult UpdateIcrrRating(icrr_rating_info model)
        {
            var result = _icrrRatingRepository.UpdateIcrrRating(model);

            if (result.status_code == "S")
                return Ok(result);

            return BadRequest(result);
        }

        /********************************************************************************************************************/

        /********************************************************************************************************************/
        [HttpDelete("delete_icrr_rating/{id}")]
        public IActionResult Delete(decimal id)
        {
            var result = _icrrRatingRepository.DeleteIcrrRating(id);
            return Ok(result);
        }
        /********************************************************************************************************************/
    }
}
