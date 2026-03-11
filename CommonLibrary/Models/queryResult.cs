using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Models
{
    public class QueryResult
    {
        public string result_id { get; set; }

        public string status_code { get; set; }

        public string error_msg { get; set; }

        public string result_url { get; set; }

        public string result_guid { get; set; }

        public string remarks { get; set; }

    }
}
