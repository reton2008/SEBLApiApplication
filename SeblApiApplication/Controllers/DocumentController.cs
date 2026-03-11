using AdminManagement.Repository.IRepository;
using CommonLibrary.Models;
using DocumentManagement.Models;
using DocumentManagement.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cPointWebService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        //******************************************************************************************************************
        ///     Controller File : DocumentController
        ///		Author          : Atikur Rahaman
        ///		Purpose         : Document uploading Controlling
        ///		Creation        : 20/11/2023
        ///		============================================================================================================
        ///		Modification History
        ///		Author	 Date        Description of change
        ///		
        //******************************************************************************************************************

        private readonly IUploadRepository _uploadRepository;
        QueryResult queryResult = new QueryResult();
        public DocumentController(IUploadRepository uploadRepository)
        {
            _uploadRepository = uploadRepository;
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("profile_image_upload")]
        [Authorize(Policy = "UserAccess")]
        public QueryResult profile_image_upload(IFormFile files)
        {
            string _module_id = HttpContext.Request.Headers["module_id"];
            if (string.IsNullOrEmpty(_module_id))
                NotFound("Module Id not Found!");
            queryResult = _uploadRepository.profile_image_upload(files, _module_id);

            return queryResult;
        }
        /*******************************************************************************************************************/




        /*******************************************************************************************************************/
        [HttpPost("single_document_upload")]
        [Authorize(Policy = "UserAccess")]
        public QueryResult single_document_upload(IFormFile files)
        {
            string _module_id = HttpContext.Request.Headers["module_id"];
            if (string.IsNullOrEmpty(_module_id))
                NotFound("Module Id not Found!");
            queryResult = _uploadRepository.single_document_upload(files, _module_id);

            return queryResult;
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_profile_img_by_queue_id")]
        [Authorize(Policy = "UserAccess")]
        public byte[] get_profile_img_by_queue_id(string _queue_id)
        {
            byte[] result = _uploadRepository.get_profile_by_queue_id(_queue_id, string.Empty);
            return result;
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_profile_img_by_user_id")]
        [Authorize(Policy = "UserAccess")]
        public byte[] get_profile_img_by_user_id(string _user_id)
        {
            byte[] result = _uploadRepository.get_profile_by_queue_id(string.Empty, _user_id);
            return result;
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpGet("get_document_by_queue_id")]
        [Authorize(Policy = "UserAccess")]
        public QueryResult get_document_by_queue_id(string _queue_id, string sl_no)
        {
            string _module_id = HttpContext.Request.Headers["module_id"];
            if (string.IsNullOrEmpty(_module_id))
                NotFound("Module Id not Found!");
            ///var result = await _uploadRepository.get_document_by_queue_id(_queue_id);
            queryResult = _uploadRepository.get_document_by_queue_id(_queue_id, sl_no, _module_id);
            return queryResult;
            
        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("delete_user_directory")]
        [Authorize(Policy = "UserAccess")]
        public QueryResult delete_user_directory()
        {
            string _module_id = HttpContext.Request.Headers["module_id"];
            if (string.IsNullOrEmpty(_module_id))
                NotFound("Module Id not Found!");

            queryResult = _uploadRepository.delete_user_directory(_module_id);
            return queryResult;

        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("upload_multiple_document")]
        [Authorize(Policy = "UserAccess")]
        public QueryResult upload_multiple_document(List<IFormFile> files)
        {
            string _module_id = HttpContext.Request.Headers["module_id"].ToString() ?? throw new ArgumentNullException("Module Id From Header not found."); ;

            queryResult = _uploadRepository.multiple_document_upload(files, _module_id);
            return queryResult;

        }
        /*******************************************************************************************************************/



        /*******************************************************************************************************************/
        [HttpPost("get_document_info_for_view")]
        [Authorize(Policy = "UserAccess")]
        public List<cp_document_core_queue_reg> get_document_inofmations_by_id(string _queue_id)
        {
            var dd = _uploadRepository.get_document_inofmations_by_id(_queue_id, string.Empty);
            return dd;

        }
        /*******************************************************************************************************************/

    }
}
