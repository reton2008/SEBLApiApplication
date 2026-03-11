using AdminManagement.Models;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace cPointWebService.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminConfigController : ControllerBase
    {
        EncryptionDecryption en = new EncryptionDecryption();

        //******************************************************************************************************************
        //	                                                                                                              //
        //	                                  Only Admin Access for security                                              //
        //	                                                                                                              //
        //******************************************************************************************************************

        /*******************************************************************************************************************/
        [HttpPost("encrypt_text")]
        //[Authorize(Roles = "Admin")]
        public IActionResult encrypttext(string encryptText)
        {
            // Handle spaces and URL-encoded characters like DecryptText does
            //encryptText = Uri.UnescapeDataString(encryptText);

            var result = en.Encryption(encryptText);
            return Content(result, "text/plain");
        }
        /*******************************************************************************************************************/


        /*******************************************************************************************************************/
        [HttpPost("decrypt_text")]
        //[Authorize(Roles = "Admin")]
        public IActionResult decrypttext(string decrypyText)
        {

            decrypyText = Uri.UnescapeDataString(decrypyText).Replace(" ", "+");
            var result = en.Decryption(decrypyText);
            return Content(result, "text/plain");  // retu
        }
        /*******************************************************************************************************************/
    }
}
