using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Constants
{
    public class responseMessage
    {
        public const string status100 = "Continue";

        public const string status200 = "Success ";

        public const string status201 = "Resource Created";

        public const string status204 = "No Content";

        public const string status301 = "Resource Moved";

        public const string status302 = "Resource Not Found";

        public const string status400 = "Bad Request";

        public const string status401 = "Unauthorized";

        public const string status404 = "Not Found";

        public const string status405 = "Method Not Found";

        public const string status429 = "Too Many Request";

        public const string status500 = "Internal Server Error";

        public const string status501 = "Not Implemented";

        public const string status502 = "Bad Gateway";

        public const string status503 = "Service Not Available";

        public const string status504 = "Gateway Timeout";

        public const string status507 = "Insufficient Storage";
    }
}
