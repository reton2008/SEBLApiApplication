using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class DbConnectionConfig
    {
        public decimal ConnectionId { get; set; }
        public string ConnName { get; set; }
        public int ConnDbType { get; set; } // 1=Oracle,2=SQL,3=MySQL,4=Postgres
        public string HostIp { get; set; }
        public int HostPort { get; set; }
        public string ServiceName { get; set; }
        public string ConnDbNm { get; set; }
        public string ConnUserId { get; set; }
        public string ConnPassword { get; set; }
        public string ExtraConnString { get; set; }
        public int IsActive { get; set; }
        public int IsDefault { get; set; }
    }
}
