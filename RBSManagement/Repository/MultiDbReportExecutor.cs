using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Data.SqlClient;       // For SQL Server
using MySql.Data.MySqlClient;          // For MySQL
using Npgsql;                          // For PostgreSQL
using Oracle.ManagedDataAccess.Client; // For Oracle
using RBSManagement.Models;
using RBSManagement.Repository.IRepository;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace RBSManagement.Repository
{
    public class MultiDbReportExecutor : IMultiDbReportExecutor
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IDynamicDbConnectionFactory _connectionFactory;

        public MultiDbReportExecutor(
            DatabaseContextReadOnly dbConnection,
        IDynamicDbConnectionFactory connectionFactory)
        {
            _dbConnection = dbConnection;
            _connectionFactory = connectionFactory;
        }

        public async Task<ReportDataResponse> ExecuteExternalReportAsync(
    int menuId,
    string parametersJson,
    string userId,
    int pageNumber,
    int pageSize,
    string sortColumn,
    string sortDirection)
        {
            // 1️⃣ Get Menu Info
            var menu = await _dbConnection.Db.QueryFirstOrDefaultAsync<dynamic>(
                @"SELECT T.CONN_ID, C.IS_DEFAULT 
          FROM CPOINT_RPT_CONFIG_MAST T
          JOIN CPOINT_RPT_DB_CONN C 
          ON T.CONN_ID = C.CONNECTION_ID
          WHERE T.MENU_ID = :id",
                new { id = menuId });

            if (menu == null)
                throw new Exception("Menu not found");

            // 2️⃣ Get DB Config
            var connConfig = await _dbConnection.Db.QueryFirstOrDefaultAsync<DbConnectionConfig>(
                "SELECT * FROM CPOINT_RPT_DB_CONN WHERE CONNECTION_ID = :id AND IS_ACTIVE = 1",
                new { id = menu.CONN_ID });

            if (connConfig == null)
                throw new Exception("Connection config not found");

            // 3️⃣ Get Stored Procedure Name from CPOINT_RPT_CONFIG_MAST
            var reportConfig = await _dbConnection.Db.QueryFirstOrDefaultAsync<dynamic>(
                "SELECT STORED_PROC_NM FROM CPOINT_RPT_CONFIG_MAST WHERE MENU_ID = :id",
                new { id = menuId });

            if (reportConfig == null)
                throw new Exception("Report configuration not found");

            string storedProcedureName = reportConfig.STORED_PROC_NM;

            // 4️⃣ Parse Parameters
            var paramDict = ParseParameters(parametersJson);

            // 5️⃣ Create dynamic connection
            using var connection = _connectionFactory.CreateConnection(connConfig);
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            string dbTypeName = GetDatabaseTypeName(connConfig.ConnDbType);

            IEnumerable<IDictionary<string, object>> resultData;
            int totalCount = 0;

            // ============================
            // 🔥 ORACLE (Dynamic REF CURSOR or normal result)
            // ============================
            if (dbTypeName == "ORACLE")
            {
                var oracleConnection = (OracleConnection)connection;

                using var cmd = oracleConnection.CreateCommand();
                cmd.CommandText = storedProcedureName;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true; // Important

                // 🔹 STEP 1: Get all configured parameters from DB
                var dbParams = await _dbConnection.Db.QueryAsync<dynamic>(
                    @"SELECT PARAMETER_NM, PARAMETER_DATATYPE
                      FROM CPOINT_RPT_CONFIG_PARAM
                      WHERE MENU_ID = :menuId
                      ORDER BY SL_NO",
                    new { menuId });

                foreach (var dbParam in dbParams)
                {
                    string paramName = dbParam.PARAMETER_NM;
                    string paramType = dbParam.PARAMETER_DATATYPE?.ToString()?.ToUpper();

                    object uiValue = null;

                    // 🔹 STEP 2: Check if UI sent value
                    if (paramDict.ContainsKey(paramName))
                        uiValue = paramDict[paramName];

                    var oracleParam = new OracleParameter
                    {
                        ParameterName = paramName,
                        Direction = ParameterDirection.Input
                    };

                    // 🔹 STEP 3: Assign value based on datatype
                    if (uiValue == null || string.IsNullOrWhiteSpace(uiValue.ToString()))
                    {
                        oracleParam.Value = DBNull.Value;
                    }
                    else
                    {
                        switch (paramType)
                        {
                            case "DATE":
                                if (DateTime.TryParse(uiValue.ToString(), out var dt))
                                {
                                    oracleParam.OracleDbType = OracleDbType.Date;
                                    oracleParam.Value = dt;
                                }
                                else
                                {
                                    oracleParam.OracleDbType = OracleDbType.Date;
                                    oracleParam.Value = DBNull.Value;
                                }
                                break;

                            case "NUMBER":
                                if (decimal.TryParse(uiValue.ToString(), out var num))
                                {
                                    oracleParam.OracleDbType = OracleDbType.Decimal;
                                    oracleParam.Value = num;
                                }
                                else
                                {
                                    oracleParam.OracleDbType = OracleDbType.Decimal;
                                    oracleParam.Value = DBNull.Value;
                                }
                                break;

                            default: // STRING / NVARCHAR2
                                oracleParam.OracleDbType = OracleDbType.Varchar2;
                                oracleParam.Value = uiValue.ToString();
                                break;
                        }
                    }

                    cmd.Parameters.Add(oracleParam);
                }

                // 🔹 STEP 4: Add REF CURSOR OUTPUT (must match procedure)
                cmd.Parameters.Add(new OracleParameter
                {
                    ParameterName = "presult_set_cur",
                    OracleDbType = OracleDbType.RefCursor,
                    Direction = ParameterDirection.Output
                });

                using var reader = await cmd.ExecuteReaderAsync();

                var result = new List<Dictionary<string, object>>();

                while (await reader.ReadAsync())
                {
                    var row = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] =
                            reader.IsDBNull(i) ? null : reader.GetValue(i);
                    }
                    result.Add(row);
                }

                resultData = result;
                totalCount = result.Count;
            }

            // ============================
            // 🔵 SQL SERVER
            // ============================
            else if (dbTypeName == "SQLSERVER")
            {
                var data = await connection.QueryAsync(
                    storedProcedureName,
                    paramDict,
                    commandType: CommandType.StoredProcedure);

                resultData = data
                    .Select(d => (IDictionary<string, object>)d)
                    .ToList();

                totalCount = resultData.Count();
            }

            // ============================
            // 🟢 MYSQL
            // ============================
            else if (dbTypeName == "MYSQL")
            {
                var data = await connection.QueryAsync(
                    storedProcedureName,
                    paramDict,
                    commandType: CommandType.StoredProcedure);

                resultData = data
                    .Select(d => (IDictionary<string, object>)d)
                    .ToList();

                totalCount = resultData.Count();
            }

            // ============================
            // 🟣 POSTGRESQL
            // ============================
            else if (dbTypeName == "POSTGRESQL")
            {
                int offset = (pageNumber - 1) * pageSize;

                string pagedQuery = storedProcedureName;

                if (!string.IsNullOrEmpty(sortColumn))
                    pagedQuery += $" ORDER BY {sortColumn} {sortDirection}";

                pagedQuery += $" LIMIT {pageSize} OFFSET {offset}";

                var data = await connection.QueryAsync(pagedQuery, paramDict);

                resultData = data
                    .Select(d => (IDictionary<string, object>)d)
                    .ToList();

                string countQuery = $"SELECT COUNT(1) FROM ({storedProcedureName}) X";
                totalCount = await connection.ExecuteScalarAsync<int>(countQuery, paramDict);
            }
            else
            {
                throw new Exception("Unsupported database type");
            }

            return new ReportDataResponse
            {
                Data = resultData
                    .Select(dict => dict.ToDictionary(k => k.Key, v => v.Value))
                    .ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        private Dictionary<string, object> ParseParameters(string json)
        {
            var dict = new Dictionary<string, object>();

            using var doc = JsonDocument.Parse(json);
            var parameters = doc.RootElement.GetProperty("parameters");

            // Enumerate properties instead of array
            foreach (var prop in parameters.EnumerateObject())
            {
                dict[prop.Name] = prop.Value.GetString();
            }

            return dict;
        }

        private string GetDatabaseTypeName(int dbType)
        {
            return dbType switch
            {
                1 => "ORACLE",
                2 => "SQLSERVER",
                3 => "MYSQL",
                4 => "POSTGRESQL",
                5 => "OTHER",
                _ => "UNKNOWN"
            };
        }
    }
}
