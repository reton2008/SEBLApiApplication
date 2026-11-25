using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Models
{
    public class AppSettings
    {
        public string DbPrefix { get; set; }
        public string DbPrefixSeblmis { get; set; }
        public string DbPrefixCmis { get; set; }
        public string DbPrefixCmisReporting { get; set; }
    }
}
