using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbConnection
{
    public class DatabaseContextReadOnly4
    {
        public string ReadConn { get; }
        public IDbConnection Db { get; }
        public DatabaseContextReadOnly4(string readConn)
        {
            ReadConn = readConn;
            Db = GetDbConnection();
        }

        public IDbConnection GetDbConnection()
        {
            var conn = new OracleConnection(ReadConn);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            OracleGlobalization info = conn.GetSessionInfo();
            info.TimeZone = "America/New_York";
            conn.SetSessionInfo(info);
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            return conn;
        }

        public void CloseConnection(DatabaseContextReadOnly4 conn)
        {
            if (conn.Db.State == ConnectionState.Open || conn.Db.State == ConnectionState.Broken)
            {
                conn.Db.Close();
            }
        }
    }
}
