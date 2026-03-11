using NLog;
using NLog.Fluent;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLibrary.Constants;
using Microsoft.AspNetCore.Http;

namespace CommonLibrary.Repository.IRepository
{
    public class LoggerManagerRepository: ILoggerManagerRepository
    {
        private readonly static NLog.ILogger logger = LogManager.GetCurrentClassLogger();
        responseMessage responseMessage = new responseMessage();
        public void LogDebug(string message)
        {
            logger.Debug(message);
        }
        /********************************************************************************************************************/
        public void LogError(string message)
        {
            try
            {
                logger.Error(message);
            }
            catch (Exception ex)
            {
                string exMsg = ex.Message;
            }

        }
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        [Obsolete]
        public void LogError(Exception ex)
        {
            Object objException = new
            {
                Type = ex.GetType().ToString(),
                StackTrace = GetStackTrace(ex),
                Source = ex.TargetSite.ReflectedType.FullName,
                InnerException = (ex.InnerException != null) ? ex.GetBaseException().Message : ex.Message,
                Method = ex.TargetSite.Name
            };

            logger.Error().Message(ex.Message).Exception(ex).Property("CustomizedException", objException).Write();
        }
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        public void LogInfo(string message)
        {
            logger.Info(message);
        }
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        public void LogWarn(string message)
        {
            logger.Warn(message);
        }
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        public string GetStackTrace(Exception x)
        {
            var st = new StackTrace(x, true);
            var frames = st.GetFrames();
            var traceString = new StringBuilder();

            foreach (var frame in frames)
            {
                if (frame.GetFileLineNumber() < 1 || frame.GetMethod().Name == "MoveNext")
                    continue;

                traceString.Append("File: " + frame.GetFileName());
                traceString.Append(", Method:" + frame.GetMethod().Name);
                traceString.Append(", LineNumber: " + frame.GetFileLineNumber());
                traceString.AppendLine();
                traceString.Append("                                  ");

            }
            return traceString.ToString();
        }
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        public string getHttpStatusMessage(string statusCode)
        {

            if (Convert.ToInt32(statusCode) == StatusCodes.Status100Continue)
                return responseMessage.status100;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status200OK)
                return responseMessage.status200;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status201Created)
                return responseMessage.status201;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status204NoContent)
                return responseMessage.status204;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status204NoContent)
                return responseMessage.status301;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status302Found)
                return responseMessage.status302;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status400BadRequest)
                return responseMessage.status400;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status401Unauthorized)
                return responseMessage.status401;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status404NotFound)
                return responseMessage.status404;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status405MethodNotAllowed)
                return responseMessage.status405;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status500InternalServerError)
                return responseMessage.status500;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status501NotImplemented)
                return responseMessage.status501;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status502BadGateway)
                return responseMessage.status502;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status503ServiceUnavailable)
                return responseMessage.status503;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status504GatewayTimeout)
                return responseMessage.status504;
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status505HttpVersionNotsupported)
                return responseMessage.status507; 
            else if (Convert.ToInt32(statusCode) == StatusCodes.Status507InsufficientStorage)
                return responseMessage.status507;
            else
                return statusCode;
        }
        /********************************************************************************************************************/
    }
}

