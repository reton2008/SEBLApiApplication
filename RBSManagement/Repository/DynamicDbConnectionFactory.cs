    using Microsoft.Data.SqlClient;
    using MySql.Data.MySqlClient;
    using Npgsql;
    using Oracle.ManagedDataAccess.Client;
    using RBSManagement.Models;
    using RBSManagement.Repository.IRepository;
    using System.Data;

namespace RBSManagement.Repository
{


    public class DynamicDbConnectionFactory : IDynamicDbConnectionFactory
    {
        public IDbConnection CreateConnection(DbConnectionConfig config)
        {
            string connString = BuildConnectionString(config);

            return config.ConnDbType switch
            {
                1 => new OracleConnection(connString),
                2 => new SqlConnection(connString),
                3 => new MySqlConnection(connString),
                4 => new NpgsqlConnection(connString),
                _ => throw new NotSupportedException("Unsupported database type")
            };
        }

        private string BuildConnectionString(DbConnectionConfig config)
        {
            if (!string.IsNullOrWhiteSpace(config.ExtraConnString))
                return config.ExtraConnString +
                       $"User Id={config.ConnUserId};Password={Decrypt(config.ConnPassword)}";

            return config.ConnDbType switch
            {
                1 => $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={config.HostIp})(PORT={config.HostPort}))(CONNECT_DATA=(SERVICE_NAME={config.ServiceName})));User Id={config.ConnUserId};Password={Decrypt(config.ConnPassword)}",
                2 => $"Server={config.HostIp},{config.HostPort};Database={config.ConnDbNm};User Id={config.ConnUserId};Password={Decrypt(config.ConnPassword)}",
                3 => $"Server={config.HostIp};Port={config.HostPort};Database={config.ConnDbNm};User Id={config.ConnUserId};Password={Decrypt(config.ConnPassword)}",
                4 => $"Host={config.HostIp};Port={config.HostPort};Database={config.ConnDbNm};Username={config.ConnUserId};Password={Decrypt(config.ConnPassword)}",
                _ => throw new NotSupportedException()
            };
        }

        private string Decrypt(string encrypted)
        {
            // TODO: Implement AES decryption
            return encrypted;
        }
    }

}
