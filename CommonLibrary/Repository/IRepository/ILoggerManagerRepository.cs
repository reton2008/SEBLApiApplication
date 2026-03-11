using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Repository.IRepository
{
    public interface ILoggerManagerRepository
    {
        void LogInfo(string message);
        void LogWarn(string message);
        void LogDebug(string message);
        void LogError(string message);
        public void LogError(Exception ex);
        string getHttpStatusMessage(string statusCode);
    }    
}

