using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CommonLibrary.Repository
{
    public class ApiSecurityRepository : IApiSecurityRepository
    {
        private readonly RequestDelegate _next;
        private QueryResult _queryResult;
        private readonly int _statusCode = (int)HttpStatusCode.BadRequest;

        /******************************************************************************************/
        /***************************** Warning *** Warning *** Warning ****************************/
        /******************************************************************************************/

        private readonly string saltText = "CITIZENSBANKPLCSALT"; //Please do not change here

        /*******************************************************************************************/
        /*******************************************************************************************/
        /*******************************************************************************************/



        /******************************************************************************************/
        /************************************ Salt Algorithm **************************************/
        /******************************************************************************************/
        public string addingSaltString(string inputString)
        {


            string result = "";
            int x = 0, a = inputString.Count(), b = saltText.Count();
            while (x < a || x < b)
            {
                if (x < a)
                    result += inputString[x];
                if (x < b)
                    result += saltText[x];
                x++;
            }
            return result;

            #region Salt Generating Old 
            //string s2 = plainText; 
            //string s1 = "CITIZENSBANKPLCSALT";
            //string[] concatArray = new string[s1.Length + s2.Length];
            //int k = 0;
            //string final = string.Empty;
            //string superFinal = string.Empty;
            //for (int i = 0; i < s1.Length; i++)
            //{
            //    for (int j = 0; j < s2.Length; j++)
            //    {
            //        if (i == j)
            //        {
            //            concatArray[k] = s1[i].ToString() + s2[j].ToString();
            //            final = string.Join("", concatArray);
            //        }
            //    }
            //    k++;
            //}
            //if (s1.Length > s2.Length)
            //{
            //    string subOne = s1.Remove(0, s2.Length);
            //    superFinal = final + subOne;
            //}
            //else if (s2.Length > s1.Length)
            //{
            //    string subTwo = s2.Remove(0, s1.Length);
            //    superFinal = final + subTwo;
            //}
            //else
            //{
            //    superFinal = final;
            //}
            //return superFinal;
            #endregion End Salt Generating



            // CORS policy  - Done 
            // SALT WITH PASSWORD - Done 
            // API access RATE LIMITINNG  - Done (in Middlware)
            // Cross Site Request Forgery (CSRF) - Done (Applying JWT) 
            // Cross Site Scripting - Xss - Done - AntiXssMiddleware 
            // Enrypt database connection & Appsetting
        }
    }  
}

