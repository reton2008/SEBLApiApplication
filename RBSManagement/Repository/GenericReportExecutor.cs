using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository
{
    using Dapper;
    using RBSManagement.Repository.IRepository;
    using System.Data;

    public class GenericReportExecutor : IReportExecutor
    {
        public async Task<IEnumerable<dynamic>> ExecuteAsync(
            IDbConnection connection,
            string query,
            Dictionary<string, object> parameters)
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            return await connection.QueryAsync(query, parameters);
        }
    }
}
